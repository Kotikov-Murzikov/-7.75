
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите R: ");
        int R = int.Parse(Console.ReadLine());
        Console.Write("Введите H: ");
        int H = int.Parse(Console.ReadLine());
        Console.Write("Введите P: ");
        int P = int.Parse(Console.ReadLine());

        const double h = 9.8;
        int f = 0;

        for (int i = 1; i <= n; i++)
        {
            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());

            double l = a * Math.PI / 180;
            double t = R / (b * Math.Cos(l));
            double y = b * t * Math.Sin(l) - h * t * t / 2; 
            

            if (y >= H && y <= H + P)
                f++;

        }
        double p = (double)f / n * 100;
        Console.WriteLine($"{p:F1}%");

    }
}