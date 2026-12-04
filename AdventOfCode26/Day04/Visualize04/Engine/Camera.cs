namespace AdventOfCode26.Day04.Visualizer;

/// <summary>Maps scene coordinates to screen pixels: scale, then translate.</summary>
readonly record struct Camera(double Sx, double Sy, double Tx, double Ty)
{
    public static readonly Camera Identity = new(1, 1, 0, 0);
    public double X(double x) => x * Sx + Tx;
    public double Y(double y) => y * Sy + Ty;
}
