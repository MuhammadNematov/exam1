public static class Math
{
    public const double PI = 3.14;
    public const double E = 2.71;

    public static double Abs(double value) => System.Math.Abs(value);
    public static float Abs(float value) => System.Math.Abs(value);
    public static int Abs(int value) => System.Math.Abs(value);
    public static double Pow(double x, double y) => System.Math.Pow(x, y);
    public static double Sqrt(int d) => System.Math.Sqrt(d);
    public static int Max(int val1, int val2) => System.Math.Max(val1, val2);
    public static int Min(int val1, int val2) => System.Math.Min(val1, val2);
}

