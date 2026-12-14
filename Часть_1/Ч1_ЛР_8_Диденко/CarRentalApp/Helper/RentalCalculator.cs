using System;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Расчёт стоимости аренды автомобиля (бизнес-логика, покрытая модульными тестами).
    /// Правила: оплата посуточно, неполные сутки считаются полными;
    /// скидка 5 % от 3 суток, 10 % от 7 суток, 20 % от 30 суток.
    /// </summary>
    public static class RentalCalculator
    {
        public static int GetDays(DateTime start, DateTime end)
        {
            if (end <= start)
            {
                throw new ArgumentException("Дата возврата должна быть позже даты выдачи");
            }
            return (int)Math.Ceiling((end - start).TotalDays);
        }

        public static decimal GetDiscountPercent(int days)
        {
            if (days < 1) throw new ArgumentOutOfRangeException(nameof(days));
            if (days >= 30) return 20;
            if (days >= 7) return 10;
            if (days >= 3) return 5;
            return 0;
        }

        public static decimal GetCost(decimal pricePerDay, int days)
        {
            if (pricePerDay <= 0) throw new ArgumentOutOfRangeException(nameof(pricePerDay));
            decimal full = pricePerDay * days;
            decimal discount = full * GetDiscountPercent(days) / 100m;
            return Math.Round(full - discount, 2);
        }

        public static decimal GetCost(decimal pricePerDay, DateTime start, DateTime end) =>
            GetCost(pricePerDay, GetDays(start, end));
    }
}
