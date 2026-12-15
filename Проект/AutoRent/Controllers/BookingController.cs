using AutoRent.Data;
using AutoRent.Models;
using AutoRent.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    public class BookingController : Controller
    {
        private readonly CarRepository _cars;
        private readonly BookingRepository _bookings;
        private readonly DirectoryRepository _directory;

        public BookingController(CarRepository cars, BookingRepository bookings, DirectoryRepository directory)
        {
            _cars = cars;
            _bookings = bookings;
            _directory = directory;
        }

        // Форма бронирования
        [HttpGet]
        public IActionResult Create(int carId, DateTime? start, DateTime? end, List<int>? services)
        {
            Car? car = _cars.GetById(carId);
            if (car == null || !car.IsActive) return NotFound();

            DateTime s = start ?? DateTime.Today.AddDays(1);
            DateTime e = end ?? s.AddDays(3);
            if (s < DateTime.Today) s = DateTime.Today;
            if (e <= s) e = s.AddDays(1);

            int firstBranch = _directory.GetBranches(onlyActive: true).Select(b => b.Id).FirstOrDefault();
            var form = new BookingForm
            {
                CarId = carId, Start = s, End = e, ServiceIds = services ?? new List<int>(),
                PickupBranchId = firstBranch, ReturnBranchId = firstBranch
            };
            return View(BuildPage(car, form));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookingForm form)
        {
            Car? car = _cars.GetById(form.CarId);
            if (car == null || !car.IsActive) return NotFound();

            // проверки дат
            if (form.Start.Date < DateTime.Today)
                ModelState.AddModelError("Form.Start", "Дата получения не может быть в прошлом");
            if (form.End.Date <= form.Start.Date)
                ModelState.AddModelError("Form.End", "Дата возврата должна быть позже даты получения");
            else if ((form.End - form.Start).TotalDays > PriceCalculator.MaxDays)
                ModelState.AddModelError("Form.End", $"Максимальный срок аренды — {PriceCalculator.MaxDays} дней");

            // пункты выдачи и возврата должны существовать и работать
            var branches = _directory.GetBranches(onlyActive: true);
            if (!branches.Any(b => b.Id == form.PickupBranchId))
                ModelState.AddModelError("Form.PickupBranchId", "Выберите пункт получения");
            if (!branches.Any(b => b.Id == form.ReturnBranchId))
                ModelState.AddModelError("Form.ReturnBranchId", "Выберите пункт возврата");

            if (ModelState.IsValid && !_bookings.IsAvailable(car.Id, form.Start, form.End))
                ModelState.AddModelError("", "Автомобиль уже забронирован или находится на обслуживании в выбранные даты. Выберите другие даты или автомобиль.");

            if (!ModelState.IsValid)
            {
                return View(BuildPage(car, form));
            }

            var services = _bookings.GetServices().Where(s => form.ServiceIds.Contains(s.Id)).ToList();
            var client = new Client
            {
                FullName = form.FullName.Trim(),
                Phone = PhoneNormalizer.Normalize(form.Phone),
                Email = form.Email.Trim(),
                DriverLicense = form.DriverLicense.Replace(" ", "")
            };

            string? code = _bookings.Create(car, client, form.Start.Date, form.End.Date,
                form.PickupBranchId, form.ReturnBranchId, services, form.Comment ?? "");
            if (code == null)
            {
                ModelState.AddModelError("", "Пока вы заполняли форму, автомобиль забронировали на эти даты.");
                return View(BuildPage(car, form));
            }
            // шаблон Post/Redirect/Get: повторное обновление страницы не создаст вторую бронь
            return RedirectToAction(nameof(Success), new { code });
        }

        public IActionResult Success(string code)
        {
            Booking? booking = _bookings.GetByCode(code);
            if (booking == null) return NotFound();
            return View(booking);
        }

        // Мои бронирования: поиск по коду и телефону
        [HttpGet]
        public IActionResult Lookup(string? code, string? phone)
        {
            var model = new LookupViewModel { Code = code, Phone = phone };
            if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(phone))
            {
                model.Searched = true;
                model.Booking = _bookings.Find(code, phone);
            }
            return View(model);
        }

        // Отмена брони клиентом (только новые и подтверждённые)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(string code, string phone)
        {
            Booking? booking = _bookings.Find(code, phone);
            if (booking == null) return NotFound();
            if (booking.Status == BookingStatus.New || booking.Status == BookingStatus.Confirmed)
            {
                // employeeId = null: в журнале статусов действие записывается как действие клиента
                _bookings.SetStatus(booking.Id, BookingStatus.Cancelled, null, "Отменено клиентом на сайте");
                TempData["Message"] = "Бронирование отменено.";
            }
            return RedirectToAction(nameof(Lookup), new { code, phone });
        }

        private BookingPageViewModel BuildPage(Car car, BookingForm form)
        {
            var services = _bookings.GetServices();
            PriceQuote? quote = null;
            if (form.End.Date > form.Start.Date)
            {
                quote = PriceCalculator.Calculate(car, form.Start, form.End,
                    services.Where(s => form.ServiceIds.Contains(s.Id)), _directory.GetDiscountRules());
            }
            return new BookingPageViewModel
            {
                Car = car, Form = form, Services = services, Quote = quote,
                Branches = _directory.GetBranches(onlyActive: true)
            };
        }
    }
}
