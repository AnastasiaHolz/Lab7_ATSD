using System;

namespace NumericalMethodsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЗАВДАННЯ ПЕРШОГО РІВНЯ (Інтегрування) ===");
            Console.WriteLine("Функція: sin(e^(x/3) + x)");
            
            Console.Write("Введіть початок інтервалу a: ");
            double a1 = double.Parse(Console.ReadLine());
            
            Console.Write("Введіть кінець інтервалу b: ");
            double b1 = double.Parse(Console.ReadLine());
            
            Console.Write("Введіть крок h: ");
            double h1 = double.Parse(Console.ReadLine());

            Func<double, double> f1 = x => Math.Sin(Math.Exp(x / 3.0) + x);

            Console.WriteLine($"\nМетод прямокутників (середніх): {IntegrationService.RectangleMethod(f1, a1, b1, h1):F6}");
            Console.WriteLine($"Метод трапецій: {IntegrationService.TrapezoidalMethod(f1, a1, b1, h1):F6}");
            Console.WriteLine($"Метод Сімпсона: {IntegrationService.SimpsonMethod(f1, a1, b1, h1):F6}\n");

            Console.WriteLine("=== ЗАВДАННЯ ДРУГОГО РІВНЯ (Пошук коренів) ===");
            Console.WriteLine("Рівняння: x^2 - 2ln(x + 1) = 0");
            
            Console.Write("Введіть початок інтервалу a: ");
            double a2 = double.Parse(Console.ReadLine());
            
            Console.Write("Введіть кінець інтервалу b: ");
            double b2 = double.Parse(Console.ReadLine());
            
            double epsilon = 0.0001; // Точність

            Func<double, double> f2 = x => Math.Pow(x, 2) - 2 * Math.Log(x + 1);
            Func<double, double> df2 = x => 2 * x - 2 / (x + 1); // Похідна для методу дотичних

            try
            {
                Console.WriteLine($"\nМетод ділення навпіл: x = {RootFindingService.BisectionMethod(f2, a2, b2, epsilon):F6}");
                Console.WriteLine($"Метод хорд: x = {RootFindingService.SecantMethod(f2, a2, b2, epsilon):F6}");
                double initialGuess = (a2 + b2) / 2.0;
                Console.WriteLine($"Метод дотичних (Ньютона): x = {RootFindingService.NewtonMethod(f2, df2, initialGuess, epsilon):F6}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}\n");
            }

            Console.WriteLine("=== ЗАВДАННЯ ТРЕТЬОГО РІВНЯ (Диференціальне рівняння) ===");
            Console.WriteLine("Рівняння: dy/dx = x^2");

            Console.Write("Введіть початкове значення x0: ");
            double x0 = double.Parse(Console.ReadLine());
            
            Console.Write("Введіть початкове значення y0 (умова Коші): ");
            double y0 = double.Parse(Console.ReadLine());
            
            Console.Write("Введіть кінцеве значення x_k: ");
            double xk = double.Parse(Console.ReadLine());
            
            Console.Write("Введіть крок h: ");
            double h3 = double.Parse(Console.ReadLine());

            Func<double, double, double> f3 = (x, y) => Math.Pow(x, 2);

            Console.WriteLine("\nРезультат (Метод Рунге-Кутта 4-го порядку):");
            DifferentialService.RungeKutta4(f3, x0, y0, xk, h3);

            Console.ReadLine();
        }
    }

    public static class IntegrationService
    {
        public static double RectangleMethod(Func<double, double> f, double a, double b, double h)
        {
            double sum = 0;
            for (double x = a + h / 2; x < b; x += h)
            {
                sum += f(x);
            }
            return h * sum;
        }

        public static double TrapezoidalMethod(Func<double, double> f, double a, double b, double h)
        {
            double sum = (f(a) + f(b)) / 2.0;
            for (double x = a + h; x < b - h / 2; x += h) 
            {
                sum += f(x);
            }
            return h * sum;
        }

        public static double SimpsonMethod(Func<double, double> f, double a, double b, double h)
        {
            int n = (int)Math.Round((b - a) / h);
            if (n % 2 != 0) n++; 
            h = (b - a) / n;

            double sum1 = 0, sum2 = 0;

            for (int i = 1; i < n; i += 2) sum1 += f(a + i * h);
            for (int i = 2; i < n - 1; i += 2) sum2 += f(a + i * h);

            return h / 3.0 * (f(a) + f(b) + 4 * sum1 + 2 * sum2);
        }
    }

    public static class RootFindingService
    {
        public static double BisectionMethod(Func<double, double> f, double a, double b, double epsilon)
        {
            if (f(a) * f(b) >= 0)
                throw new ArgumentException("Функція не змінює знак на кінцях інтервалу.");

            double c = a;
            while ((b - a) >= epsilon)
            {
                c = (a + b) / 2;
                if (f(c) == 0.0) break;
                else if (f(c) * f(a) < 0) b = c;
                else a = c;
            }
            return c;
        }

        public static double SecantMethod(Func<double, double> f, double a, double b, double epsilon)
        {
            double x0 = a, x1 = b, x2 = 0;
            while (Math.Abs(x1 - x0) > epsilon)
            {
                x2 = x1 - f(x1) * (x1 - x0) / (f(x1) - f(x0));
                x0 = x1;
                x1 = x2;
            }
            return x2;
        }

        public static double NewtonMethod(Func<double, double> f, Func<double, double> df, double initialGuess, double epsilon)
        {
            double x = initialGuess;
            double xNext = x - f(x) / df(x);

            while (Math.Abs(xNext - x) > epsilon)
            {
                x = xNext;
                xNext = x - f(x) / df(x);
            }
            return xNext;
        }
    }

    public static class DifferentialService
    {
        public static void RungeKutta4(Func<double, double, double> f, double x0, double y0, double xk, double h)
        {
            double x = x0;
            double y = y0;

            Console.WriteLine(new string('-', 30));
            Console.WriteLine($"| {"x",-10} | {"y",-13} |");
            Console.WriteLine(new string('-', 30));
            Console.WriteLine($"| {x,-10:F4} | {y,-13:F6} |");

            while (x < xk - h / 2) 
            {
                double k1 = h * f(x, y);
                double k2 = h * f(x + h / 2.0, y + k1 / 2.0);
                double k3 = h * f(x + h / 2.0, y + k2 / 2.0);
                double k4 = h * f(x + h, y + k3);

                y += (k1 + 2 * k2 + 2 * k3 + k4) / 6.0;
                x += h;

                Console.WriteLine($"| {x,-10:F4} | {y,-13:F6} |");
            }
            Console.WriteLine(new string('-', 30));
        }
    }
}