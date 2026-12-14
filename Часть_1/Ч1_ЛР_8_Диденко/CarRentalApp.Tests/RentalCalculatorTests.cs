using System;
using CarRentalApp.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CarRentalApp.Tests
{
    /// <summary>
    /// Модульные тесты расчёта стоимости аренды
    /// </summary>
    [TestClass]
    public class RentalCalculatorTests
    {
        [TestMethod]
        public void GetDays_OneDay()
        {
            DateTime start = new DateTime(2026, 11, 20, 10, 0, 0);
            Assert.AreEqual(1, RentalCalculator.GetDays(start, start.AddDays(1)));
        }

        [TestMethod]
        public void GetDays_PartialDayIsRoundedUp()
        {
            // 1 сутки и 2 часа — оплачиваются 2 суток
            DateTime start = new DateTime(2026, 11, 20, 10, 0, 0);
            Assert.AreEqual(2, RentalCalculator.GetDays(start, start.AddHours(26)));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetDays_EndBeforeStart_Throws()
        {
            DateTime start = new DateTime(2026, 11, 20);
            RentalCalculator.GetDays(start, start.AddDays(-1));
        }

        [TestMethod]
        public void GetDiscountPercent_Boundaries()
        {
            Assert.AreEqual(0m, RentalCalculator.GetDiscountPercent(1));
            Assert.AreEqual(0m, RentalCalculator.GetDiscountPercent(2));
            Assert.AreEqual(5m, RentalCalculator.GetDiscountPercent(3));
            Assert.AreEqual(5m, RentalCalculator.GetDiscountPercent(6));
            Assert.AreEqual(10m, RentalCalculator.GetDiscountPercent(7));
            Assert.AreEqual(10m, RentalCalculator.GetDiscountPercent(29));
            Assert.AreEqual(20m, RentalCalculator.GetDiscountPercent(30));
        }

        [TestMethod]
        public void GetCost_WithoutDiscount()
        {
            Assert.AreEqual(5000m, RentalCalculator.GetCost(2500m, 2));
        }

        [TestMethod]
        public void GetCost_WeekDiscount()
        {
            // 4800 * 7 = 33600, скидка 10 % -> 30240
            Assert.AreEqual(30240m, RentalCalculator.GetCost(4800m, 7));
        }

        [TestMethod]
        public void GetCost_ByDates()
        {
            DateTime start = new DateTime(2026, 12, 1);
            DateTime end = new DateTime(2026, 12, 4); // 3 суток, скидка 5 %
            Assert.AreEqual(10260m, RentalCalculator.GetCost(3600m, start, end));
        }

        [TestMethod]
        public void GetCost_ZeroPrice_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => RentalCalculator.GetCost(0m, 3));
        }
    }
}
