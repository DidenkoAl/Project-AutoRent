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
    /// Расчёт стоимости аренды: посуточно, скидка за длительность по правилам из таблицы DiscountRules
    /// (по умолчанию 5 % от 3 суток, 10 % от 7 суток, 20 % от 30 суток), плюс дополнительные услуги.
    /// Правила по умолчанию совпадают с классом RentalCalculator из ЛР 8 части 1.
    /// </summary>
    public static class PriceCalculator
    {
        public const int MaxDays = 90;

        /// <summary>Правила скидок для начального заполнения базы.</summary>
        public static readonly IReadOnlyList<DiscountRule> DefaultRules = new[]
        {
            new DiscountRule { MinDays = 3, Percent = 5 },
            new DiscountRule { MinDays = 7, Percent = 10 },
            new DiscountRule { MinDays = 30, Percent = 20 }
        };

        public static int GetDays(DateTime start, DateTime end)
        {
            if (end.Date <= start.Date)
            {
                throw new ArgumentException("Дата возврата должна быть позже даты получения");
            }
            return (end.Date - start.Date).Days;
        }

        /// <summary>Скидка — по правилу с наибольшим порогом, который не превышает срок аренды.</summary>
        public static decimal GetDiscountPercent(int days, IEnumerable<DiscountRule> rules)
        {
            DiscountRule? rule = rules.Where(r => r.MinDays <= days).OrderByDescending(r => r.MinDays).FirstOrDefault();
            return rule?.Percent ?? 0;
        }

        public static PriceQuote Calculate(Car car, DateTime start, DateTime end, IEnumerable<ExtraService> services,
            IEnumerable<DiscountRule> rules)
        {
            int days = GetDays(start, end);
            var quote = new PriceQuote
            {
                Days = days,
                PricePerDay = car.PricePerDay,
                BasePrice = car.PricePerDay * days,
                DiscountPercent = GetDiscountPercent(days, rules),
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
