class FreeFall
{
    public static void Main()
    {
        double t = 0.0, a = 9.8, v = 0.0, y = 0.0, T = 10.0, N = 25, b = 0.035, m = 4;

        double dt = T / N;

        SimpleMethodAirResistance(t, a, v, y, N, dt, b, m);
    }

    public static void SimpleMethod(double t, double a, double v, double y, double N, double dt)
    {
        Console.WriteLine("    i         t            a            v            y");
        Console.WriteLine("___________________________________________________________");
        for (int i = 0; i <= N; i++)
        {
            Console.WriteLine($"    {i}     {t:0.000000}     {a:0.000000}     {v:0.000000}     {y:0.000000}");
            t += dt;
            y += v * dt;
            v += a * dt;
        }
    }

    public static void ImprovedMethod(double t, double a, double v, double y, double N, double dt)
    {
        Console.WriteLine("    i         t            a            v            y");
        Console.WriteLine("___________________________________________________________");
        for (int i = 0; i <= N; i++)
        {
            Console.WriteLine($"    {i}     {t:0.000000}     {a:0.000000}     {v:0.000000}     {y:0.000000}");
            t += dt;
            y += (v + (v + (a*dt)))/2 * dt;
            v += a * dt;
        }
    }

    public static void SimpleMethodAirResistance(double t, double a, double v, double y, double N, double dt, double b, double m)
    {
        Console.WriteLine("    i         t            a            v            y");
        Console.WriteLine("___________________________________________________________");
        for (int i = 0; i <= N; i++)
        {
            Console.WriteLine($"    {i}     {t:0.000000}     {a:0.000000}     {v:0.000000}     {y:0.000000}");
            a = 9.8 - (b / m) * v * v;
            t += dt;
            y += v * dt;
            v += a * dt;
        }
    }
}