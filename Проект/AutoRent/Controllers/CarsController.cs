using AutoRent.Data;
using AutoRent.Models;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarRepository _cars;
        private readonly BookingRepository _bookings;
        private readonly DirectoryRepository _directory;

        public CarsController(CarRepository cars, BookingRepository bookings, DirectoryRepository directory)
        {
            _cars = cars;
            _bookings = bookings;
            _directory = directory;
        }

        // Каталог: /Cars?CategoryId=2&Transmission=АКПП&Start=2026-11-20&End=2026-11-23
        public IActionResult Index(CarFilter filter)
        {
            // некорректный период дат игнорируется
            if (filter.Start.HasValue && filter.End.HasValue &&
                (filter.End <= filter.Start || filter.Start < DateTime.Today))
            {
                filter.Start = null;
                filter.End = null;
            }
            var model = new CatalogViewModel
            {
                Filter = filter,
                Cars = _cars.Search(filter),
                Categories = _cars.GetCategories(),
                Brands = _cars.GetBrands().Where(b => b.CarsCount > 0).ToList()
            };
            return View(model);
        }

        // Карточка автомобиля
        public IActionResult Details(int id, DateTime? start, DateTime? end)
        {
            Car? car = _cars.GetById(id);
            if (car == null || !car.IsActive) return NotFound();

            DateTime s = start ?? DateTime.Today.AddDays(1);
            DateTime e = end ?? s.AddDays(3);
            if (e <= s) e = s.AddDays(1);

            var model = new CarDetailsViewModel
            {
                Car = car,
                Services = _bookings.GetServices(),
                BusyPeriods = _bookings.GetBusyPeriods(id),
                DiscountRules = _directory.GetDiscountRules(),
                Similar = _cars.Search(new CarFilter { CategoryId = car.CategoryId })
                               .Where(c => c.Id != car.Id).Take(3).ToList(),
                Start = s,
                End = e
            };
            return View(model);
        }

        // AJAX: расчёт стоимости и проверка занятости без перезагрузки страницы
        // GET /Cars/Quote?id=5&start=2026-11-20&end=2026-11-23&services=1&services=4
        [HttpGet]
        public IActionResult Quote(int id, DateTime start, DateTime end, List<int> services)
        {
            Car? car = _cars.GetById(id);
            if (car == null) return NotFound();
            if (end <= start)
            {
                return Json(new { ok = false, error = "Дата возврата должна быть позже даты получения" });
            }
            if (start < DateTime.Today)
            {
                return Json(new { ok = false, error = "Дата получения не может быть в прошлом" });
            }
            if ((end - start).TotalDays > PriceCalculator.MaxDays)
            {
                return Json(new { ok = false, error = $"Максимальный срок аренды — {PriceCalculator.MaxDays} дней" });
            }

            var selected = _bookings.GetServices().Where(s => services.Contains(s.Id)).ToList();
            PriceQuote q = PriceCalculator.Calculate(car, start, end, selected, _directory.GetDiscountRules());
            bool available = _bookings.IsAvailable(id, start, end);
            return Json(new
            {
                ok = true,
                available,
                days = q.Days,
                basePrice = q.BasePrice,
                discountPercent = q.DiscountPercent,
                discountAmount = q.DiscountAmount,
                servicesPrice = q.ServicesPrice,
                total = q.TotalPrice,
                deposit = q.Deposit
            });
        }
    }
}
