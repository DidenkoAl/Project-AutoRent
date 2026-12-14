using System.Globalization;

namespace AjaxXmlApp
{
    /// <summary>
    /// Калькулятор для четырёх арифметических операций (серверная часть).
    /// Аналог PHP-сценария калькулятора, который вызывался из формы.
    /// </summary>
    public static class Calculator
    {
        public static bool TryParse(string? text, out double value) =>
            double.TryParse((text ?? "").Trim().Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out value);

        /// <summary>
        /// Возвращает результат или текст ошибки.
        /// </summary>
        public static (bool Ok, double Value, string Message) Calculate(double a, double b, string? op)
        {
            switch (op)
            {
                case "add": return (true, a + b, "");
                case "sub": return (true, a - b, "");
                case "mul": return (true, a * b, "");
                case "div":
                    if (b == 0) return (false, 0, "Деление на ноль невозможно");
                    return (true, a / b, "");
                default:
                    return (false, 0, "Неизвестная операция");
            }
        }

        public static string Symbol(string? op) => op switch
        {
            "add" => "+",
            "sub" => "−",
            "mul" => "×",
            "div" => "÷",
            _ => "?"
        };

        public static string Format(double value) =>
            Math.Round(value, 10).ToString("0.##########", CultureInfo.InvariantCulture);
    }
}
