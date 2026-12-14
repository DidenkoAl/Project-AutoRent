using AutoRent.Data;
using AutoRent.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    /// <summary>
    /// Панель администратора: автопарк, бронирования, клиенты.
    /// Доступна только после входа (атрибут [Authorize]).
    /// </summary>
    [Authorize]
    public class AdminController : Controller
    {
        private readonly CarRepository _cars;
        private readonly BookingRepository _bookings;

        public AdminController(CarRepository cars, BookingRepository bookings)
        {
            _cars = cars;
            _bookings = bookings;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                Stats = _bookings.GetStats(),
                Upcoming = _bookings.GetUpcoming(14)
            };
            return View(model);
        }

        // ---------------- Автомобили ----------------

        public IActionResult Cars()
        {
            ViewBag.Categories = _cars.GetCategories();
            return View(_cars.GetAll());
        }

        [HttpGet]
        public IActionResult CarCreate()
        {
            var car = new Car { Year = DateTime.Today.Year, Seats = 5, PricePerDay = 3000, Deposit = 15000 };
            return View("CarForm", new CarFormViewModel { Car = car, Categories = _cars.GetCategories() });
        }

        [HttpGet]
        public IActionResult CarEdit(int id)
        {
            Car? car = _cars.GetById(id);
            if (car == null) return NotFound();
            return View("CarForm", new CarFormViewModel { Car = car, Categories = _cars.GetCategories() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CarSave(CarFormViewModel model)
        {
            Car car = model.Car;
            ValidateCar(car);
            if (!ModelState.IsValid)
            {
                model.Categories = _cars.GetCategories();
                return View("CarForm", model);
            }
            if (car.Id == 0)
            {
                car.Id = _cars.Insert(car);
                TempData["Message"] = $"Автомобиль {car.Title} добавлен.";
            }
            else
            {
                _cars.Update(car);
                TempData["Message"] = $"Изменения по {car.Title} сохранены.";
            }
            return RedirectToAction(nameof(Cars));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CarDelete(int id)
        {
            Car? car = _cars.GetById(id);
            if (car == null) return NotFound();
            TempData["Message"] = _cars.Delete(id)
                ? $"Автомобиль {car.Title} удалён."
                : $"У {car.Title} есть бронирования, поэтому он не удалён, а снят с публикации.";
            return RedirectToAction(nameof(Cars));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CategoryAdd(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Введите название класса.";
            }
            else if (_cars.GetCategories().Any(c => string.Equals(c.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "Такой класс уже есть.";
            }
            else
            {
                _cars.AddCategory(new Category { Name = name.Trim(), Description = description?.Trim() ?? "" });
                TempData["Message"] = $"Класс «{name.Trim()}» добавлен.";
            }
            return RedirectToAction(nameof(Cars));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CategoryDelete(int id)
        {
            bool deleted = _cars.DeleteCategory(id);
            TempData[deleted ? "Message" : "Error"] = deleted
                ? "Класс удалён."
                : "Нельзя удалить класс, в котором есть автомобили.";
            return RedirectToAction(nameof(Cars));
        }

        // ---------------- Бронирования ----------------

        public IActionResult Bookings(string? status, string? q)
        {
            ViewBag.Status = status;
            ViewBag.Query = q;
            return View(_bookings.GetAll(status, q));
        }

        public IActionResult BookingDetails(int id)
        {
            Booking? booking = _bookings.GetById(id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetStatus(int id, string status, string? returnTo)
        {
            if (!BookingStatus.All.Contains(status)) return BadRequest();
            _bookings.SetStatus(id, status);
            TempData["Message"] = $"Статус изменён на «{status}».";
            return returnTo == "list"
                ? RedirectToAction(nameof(Bookings))
                : RedirectToAction(nameof(BookingDetails), new { id });
        }

        public IActionResult Clients()
        {
            return View(_bookings.GetClients());
        }

        private void ValidateCar(Car car)
        {
            if (string.IsNullOrWhiteSpace(car.Brand)) ModelState.AddModelError("Car.Brand", "Укажите марку");
            if (string.IsNullOrWhiteSpace(car.Model)) ModelState.AddModelError("Car.Model", "Укажите модель");
            if (car.Year < 1990 || car.Year > DateTime.Today.Year + 1)
                ModelState.AddModelError("Car.Year", $"Год выпуска — от 1990 до {DateTime.Today.Year + 1}");
            if (car.PricePerDay <= 0) ModelState.AddModelError("Car.PricePerDay", "Цена должна быть больше нуля");
            if (car.Deposit < 0) ModelState.AddModelError("Car.Deposit", "Залог не может быть отрицательным");
            if (car.Seats < 2 || car.Seats > 9) ModelState.AddModelError("Car.Seats", "Мест — от 2 до 9");
            if (!CarFormViewModel.Transmissions.Contains(car.Transmission)) car.Transmission = "АКПП";
            if (!CarFormViewModel.Fuels.Contains(car.Fuel)) car.Fuel = "Бензин";
            if (!CarFormViewModel.BodyTypes.Any(b => b.Value == car.BodyType)) car.BodyType = "sedan";
            if (string.IsNullOrWhiteSpace(car.Color) || !System.Text.RegularExpressions.Regex.IsMatch(car.Color, "^#[0-9A-Fa-f]{6}$"))
                car.Color = "#2563EB";
            if (!_cars.GetCategories().Any(c => c.Id == car.CategoryId))
                ModelState.AddModelError("Car.CategoryId", "Выберите класс");
        }
    }
}
