@echo off
rem Runs the Day 02 visualizer. Works from any folder or by double-clicking.
dotnet run "%~dp0Visualize02.cs" -a x64 -p:WindowsAppSDKSelfContained=true
if errorlevel 1 pause
