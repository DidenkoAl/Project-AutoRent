using System.Globalization;

namespace AutoRent.Services
{
    /// <summary>Форматирование значений для вывода на страницах.</summary>
    public static class Fmt
    {
        private static readonly CultureInfo Ru = new("ru-RU");

        public static string Money(decimal value) => value.ToString("#,0", Ru) + " ₽";

        public static string Date(DateTime value) => value.ToString("dd.MM.yyyy", Ru);

        public static string DateLong(DateTime value) => value.ToString("d MMMM yyyy", Ru);

        public static string Iso(DateTime value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>Склонение: 1 сутки, 2 суток, 5 суток.</summary>
        public static string Days(int n) => n % 10 == 1 && n % 100 != 11 ? $"{n} сутки" : $"{n} суток";

        public static string Seats(int n) => n % 10 == 1 && n % 100 != 11 ? $"{n} место"
            : n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 10 || n % 100 >= 20) ? $"{n} места" : $"{n} мест";

        public static string Phone(string phone)
        {
            string d = new string(phone.Where(char.IsDigit).ToArray());
            return d.Length == 11 ? $"+{d[0]} ({d.Substring(1, 3)}) {d.Substring(4, 3)}-{d.Substring(7, 2)}-{d.Substring(9, 2)}" : phone;
        }
    }
}
