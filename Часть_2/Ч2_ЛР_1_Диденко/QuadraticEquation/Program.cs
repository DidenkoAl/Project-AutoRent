// Лабораторная работа 1 (часть 2). Основы языка C#.
// Контрольное задание: консольное приложение для вычисления корней
// квадратного уравнения a*x^2 + b*x + c = 0.
// Выполнил: Диденко А. Д., группа 241-363

using System.Globalization;
using System.Text;

namespace QuadraticEquation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Решение квадратного уравнения a*x^2 + b*x + c = 0");
            Console.WriteLine("Дробные числа можно вводить через точку или запятую.");
            Console.WriteLine();

            bool again = true;
            while (again)
            {
                double a = ReadCoefficient("a");
                double b = ReadCoefficient("b");
                double c = ReadCoefficient("c");

                Console.WriteLine();
                Console.WriteLine($"Уравнение: {a}*x^2 + ({b})*x + ({c}) = 0");
                Console.WriteLine(Solver.Solve(a, b, c));
                Console.WriteLine();

                Console.Write("Решить ещё одно уравнение? (д/н): ");
                string? answer = Console.ReadLine();
                again = answer != null &&
                        (answer.Trim().ToLower() == "д" || answer.Trim().ToLower() == "y");
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Чтение коэффициента с клавиатуры. Используются методы
        /// Console.ReadLine() и Convert.ToDouble(string), как требует задание.
        /// При ошибке ввода запрос повторяется.
        /// </summary>
        static double ReadCoefficient(string name)
        {
            while (true)
            {
                Console.Write($"Введите коэффициент {name}: ");
                string? line = Console.ReadLine();
                if (line == null)
                {
                    // конец входного потока (например, Ctrl+D)
                    Environment.Exit(0);
                }
                try
                {
                    // приводим разделитель к точке и разбираем в инвариантной культуре
                    string normalized = line.Trim().Replace(',', '.');
                    return Convert.ToDouble(normalized, CultureInfo.InvariantCulture);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: нужно ввести число. Повторите ввод.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: слишком большое число. Повторите ввод.");
                }
            }
        }
    }

    /// <summary>
    /// Класс, вычисляющий корни уравнения.
    /// </summary>
    public static class Solver
    {
        private const double Eps = 1e-12;

        public static string Solve(double a, double b, double c)
        {
            // a = 0: уравнение вырождается в линейное b*x + c = 0
            if (Math.Abs(a) < Eps)
            {
                if (Math.Abs(b) < Eps)
                {
                    return Math.Abs(c) < Eps
                        ? "a = b = c = 0: любое x является решением."
                        : "a = b = 0, c ≠ 0: решений нет.";
                }
                double x = -c / b;
                return $"a = 0, уравнение линейное. Корень: x = {Format(x)}";
            }

            double d = b * b - 4 * a * c; // дискриминант
            string result = $"Дискриминант D = {Format(d)}\n";

            if (d > Eps)
            {
                double sqrtD = Math.Sqrt(d);
                double x1 = (-b + sqrtD) / (2 * a);
                double x2 = (-b - sqrtD) / (2 * a);
                result += $"D > 0, два действительных корня:\nx1 = {Format(x1)}\nx2 = {Format(x2)}";
            }
            else if (Math.Abs(d) <= Eps)
            {
                double x = -b / (2 * a);
                result += $"D = 0, один корень (кратности 2):\nx = {Format(x)}";
            }
            else
            {
                double re = -b / (2 * a);
                double im = Math.Sqrt(-d) / (2 * Math.Abs(a));
                result += "D < 0, действительных корней нет.\n" +
                          $"Комплексные корни: x1 = {Format(re)} + {Format(im)}i, " +
                          $"x2 = {Format(re)} - {Format(im)}i";
            }
            return result;
        }

        // "+ 0.0" убирает отрицательный ноль (-0) при выводе
        private static string Format(double value) =>
            (Math.Round(value, 6) + 0.0).ToString(CultureInfo.InvariantCulture);
    }
}
