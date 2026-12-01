<#
.SYNOPSIS
  Smoke-tests a day's visualizer through UI Automation.

.DESCRIPTION
  Builds AdventOfCode26/DayNN/VisualizeNN.cs, then for every start card (a button whose name
  starts with "Play ") launches the app from an unrelated folder, clicks the card and waits for
  the run to finish: the Pause button turns disabled and a "... = <answer>" text is on screen.
  Fails on Reactor's "Render error" text, a "Mismatch" text, a crash, or a timeout.
  -Controls also checks Pause / Resume / Replay / Back on the first card.
  Exit code 0 when every check passes, 1 otherwise.

  Keep this file ASCII: Windows PowerShell 5.1 reads BOM-less scripts as ANSI.

.EXAMPLE
  powershell -NoProfile -File tools/Probe-Visualizer.ps1 -Day 1 -Controls
#>
param(
    [Parameter(Mandatory = $true)] [int]$Day,
    [int]$TimeoutSeconds = 40,
    [switch]$Controls
)

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes

$dd = '{0:D2}' -f $Day
$source = Join-Path (Split-Path $PSScriptRoot -Parent) "AdventOfCode26\Day$dd\Visualize$dd.cs"
if (-not (Test-Path $source)) { Write-Host "FAIL no visualizer at $source"; exit 1 }

# --- build -------------------------------------------------------------------------------------
Write-Host "build  Visualize$dd.cs"
$buildOut = & dotnet build $source -a x64 -p:WindowsAppSDKSelfContained=true 2>&1 | ForEach-Object { "$_" }
if ($LASTEXITCODE -ne 0) {
    $buildOut | Where-Object { $_ -match 'error|warning' } | Select-Object -First 20 | ForEach-Object { Write-Host "  $_" }
    Write-Host 'FAIL build'
    exit 1
}
$dllLine = $buildOut | Where-Object { $_ -match "Visualize$dd\.cs -> (.+\.dll)" } | Select-Object -First 1
if (-not $dllLine) { Write-Host 'FAIL could not find the build output path'; exit 1 }
$null = $dllLine -match "Visualize$dd\.cs -> (.+\.dll)"
$exe = [IO.Path]::ChangeExtension($Matches[1].Trim(), '.exe')

# --- UI Automation helpers ---------------------------------------------------------------------
function Start-App {
    $p = Start-Process $exe -WorkingDirectory "$env:SystemDrive\" -PassThru
    $cond = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
    for ($i = 0; $i -lt 80; $i++) {
        Start-Sleep -Milliseconds 250
        $w = [System.Windows.Automation.AutomationElement]::RootElement.FindFirst(
            [System.Windows.Automation.TreeScope]::Children, $cond)
        if ($w) { return @{ Process = $p; Window = $w } }
    }
    Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
    throw 'no window within 20s'
}

function Stop-App($app) {
    if ($app -and -not $app.Process.HasExited) { Stop-Process -Id $app.Process.Id -Force }
}

function Get-Texts($window) {
    @($window.FindAll([System.Windows.Automation.TreeScope]::Descendants,
            [System.Windows.Automation.Condition]::TrueCondition) |
        ForEach-Object { $_.Current.Name } | Where-Object { $_ })
}

function Find-Button($window, [string]$like) {
    $cond = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
        [System.Windows.Automation.ControlType]::Button)
    @($window.FindAll([System.Windows.Automation.TreeScope]::Descendants, $cond)) |
        Where-Object { $_.Current.Name -like $like } | Select-Object -First 1
}

function Invoke-Button($window, [string]$like) {
    $b = Find-Button $window $like
    if (-not $b) { return $false }
    $b.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    return $true
}

function Get-Problem($texts) {
    $hit = $texts | Where-Object { $_ -match '^(Render error|Mismatch)' } | Select-Object -First 1
    if ($hit) { (($hit -split "`n") | Select-Object -First 3) -join ' | ' }
}

# --- discover the start cards ------------------------------------------------------------------
$app = Start-App
try {
    $cond = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
        [System.Windows.Automation.ControlType]::Button)
    $cards = @($app.Window.FindAll([System.Windows.Automation.TreeScope]::Descendants, $cond) |
        ForEach-Object { $_.Current.Name } | Where-Object { $_ -like 'Play *' })
}
finally { Stop-App $app }
if ($cards.Count -eq 0) { Write-Host "FAIL no start cards (buttons named 'Play ...')"; exit 1 }

$failures = 0

# --- play every card to the end ----------------------------------------------------------------
foreach ($card in $cards) {
    $app = Start-App
    $result = $null
    try {
        $null = Invoke-Button $app.Window $card
        $clock = [Diagnostics.Stopwatch]::StartNew()
        while (-not $result -and $clock.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
            Start-Sleep -Milliseconds 500
            if ($app.Process.HasExited) { $result = "FAIL crashed, exit code $($app.Process.ExitCode)"; break }

            $texts = Get-Texts $app.Window
            $problem = Get-Problem $texts
            if ($problem) { $result = "FAIL $problem"; break }

            $pause = Find-Button $app.Window 'Pause'
            if ($pause -and -not $pause.Current.IsEnabled) {
                Start-Sleep -Milliseconds 800 # let a late Mismatch line render
                $texts = Get-Texts $app.Window
                $problem = Get-Problem $texts
                $answer = $texts | Where-Object { $_ -match '= [\d,]+$' } | Select-Object -First 1
                $result = if ($problem) { "FAIL $problem" }
                          elseif ($answer) { "ok   $answer" }
                          else { "FAIL finished without a '... = <answer>' text" }
            }
        }
        if (-not $result) { $result = "FAIL not finished after ${TimeoutSeconds}s (Pause never disabled)" }
    }
    finally { Stop-App $app }

    Write-Host "card   $card  $result"
    if ($result -like 'FAIL*') { $failures++ }
}

# --- controls on the first card ----------------------------------------------------------------
if ($Controls) {
    $app = Start-App
    try {
        $null = Invoke-Button $app.Window $cards[0]
        Start-Sleep -Seconds 3

        $checks = [ordered]@{}
        $checks['pause freezes'] = (Invoke-Button $app.Window 'Pause') -and $(
            Start-Sleep -Milliseconds 400
            $before = (Get-Texts $app.Window) -join "`n"
            Start-Sleep -Seconds 2
            $before -eq ((Get-Texts $app.Window) -join "`n"))
        $checks['resume moves'] = (Invoke-Button $app.Window 'Resume') -and $(
            $before = (Get-Texts $app.Window) -join "`n"
            Start-Sleep -Milliseconds 1500
            $before -ne ((Get-Texts $app.Window) -join "`n"))
        $checks['replay'] = (Invoke-Button $app.Window 'Replay') -and $(
            Start-Sleep -Milliseconds 800
            -not (Get-Problem (Get-Texts $app.Window)))
        $checks['back to cards'] = (Invoke-Button $app.Window '*Back') -and $(
            Start-Sleep -Milliseconds 800
            [bool](Find-Button $app.Window 'Play *'))

        foreach ($name in $checks.Keys) {
            $state = if ($checks[$name]) { 'ok  ' } else { 'FAIL' }
            Write-Host "control $state $name"
            if (-not $checks[$name]) { $failures++ }
        }
    }
    finally { Stop-App $app }
}

if ($failures -gt 0) { Write-Host "FAIL $failures check(s)"; exit 1 }
Write-Host 'PASS'
exit 0
