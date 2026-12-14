using AutoRent.Models;

namespace AutoRent.Services
{
    /// <summary>Расшифровка стоимости аренды.</summary>
    public class PriceQuote
    {
        public int Days { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal BasePrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ServicesPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Deposit { get; set; }
        public List<(string Name, decimal Price)> ServiceLines { get; set; } = new();
    }

    /// <summary>
    /// Расчёт стоимости аренды: посуточно, скидка за длительность
    /// (5 % от 3 суток, 10 % от 7 суток, 20 % от 30 суток), плюс дополнительные услуги.
    /// Правила совпадают с классом RentalCalculator из ЛР 8 части 1.
    /// </summary>
    public static class PriceCalculator
    {
        public const int MaxDays = 90;

        public static int GetDays(DateTime start, DateTime end)
        {
            if (end.Date <= start.Date)
            {
                throw new ArgumentException("Дата возврата должна быть позже даты получения");
            }
            return (end.Date - start.Date).Days;
        }

        public static decimal GetDiscountPercent(int days)
        {
            if (days >= 30) return 20;
            if (days >= 7) return 10;
            if (days >= 3) return 5;
            return 0;
        }

        public static PriceQuote Calculate(Car car, DateTime start, DateTime end, IEnumerable<ExtraService> services)
        {
            int days = GetDays(start, end);
            var quote = new PriceQuote
            {
                Days = days,
                PricePerDay = car.PricePerDay,
                BasePrice = car.PricePerDay * days,
                DiscountPercent = GetDiscountPercent(days),
                Deposit = car.Deposit
            };
            quote.DiscountAmount = Math.Round(quote.BasePrice * quote.DiscountPercent / 100m, 0);

            foreach (ExtraService s in services)
            {
                decimal price = s.IsDaily ? s.Price * days : s.Price;
                quote.ServiceLines.Add((s.Name, price));
                quote.ServicesPrice += price;
            }
            quote.TotalPrice = quote.BasePrice - quote.DiscountAmount + quote.ServicesPrice;
            return quote;
        }
    }
}
