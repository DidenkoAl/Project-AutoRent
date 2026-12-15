using System.Security.Claims;
using AutoRent.Data;
using AutoRent.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    /// <summary>
    /// Панель управления: автопарк, бронирования, обслуживание, клиенты, справочники и сотрудники.
    /// Доступна только после входа (атрибут [Authorize]); тарифы и сотрудники — только роли «Администратор».
    /// </summary>
    [Authorize]
    public class AdminController : Controller
    {
        private readonly CarRepository _cars;
        private readonly BookingRepository _bookings;
        private readonly DirectoryRepository _directory;
        private readonly EmployeeRepository _employees;
        private readonly MaintenanceRepository _maintenance;

        public AdminController(CarRepository cars, BookingRepository bookings, DirectoryRepository directory,
            EmployeeRepository employees, MaintenanceRepository maintenance)
        {
            _cars = cars;
            _bookings = bookings;
            _directory = directory;
            _employees = employees;
            _maintenance = maintenance;
        }

        /// <summary>Идентификатор вошедшего сотрудника (из cookie) — для журнала статусов.</summary>
        private int? CurrentEmployeeId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : null;

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                Stats = _bookings.GetStats(),
                Upcoming = _bookings.GetUpcoming(14)
            };
            return View(model);
        }

        // ---------------- Автомобили, классы, марки ----------------

        public IActionResult Cars()
        {
            ViewBag.Categories = _cars.GetCategories();
            ViewBag.Brands = _cars.GetBrands();
            return View(_cars.GetAll());
        }

        [HttpGet]
        public IActionResult CarCreate()
        {
            var car = new Car { Year = DateTime.Today.Year, Seats = 5, PricePerDay = 3000, Deposit = 15000 };
            return View("CarForm", NewCarForm(car));
        }

        [HttpGet]
        public IActionResult CarEdit(int id)
        {
            Car? car = _cars.GetById(id);
            if (car == null) return NotFound();
            return View("CarForm", NewCarForm(car));
        }

        private CarFormViewModel NewCarForm(Car car) =>
            new CarFormViewModel { Car = car, Categories = _cars.GetCategories(), Brands = _cars.GetBrands() };

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CarSave(CarFormViewModel model)
        {
            Car car = model.Car;
            ValidateCar(car);
            if (!ModelState.IsValid)
            {
                return View("CarForm", NewCarForm(car));
            }
            car.Brand = _cars.GetBrands().First(b => b.Id == car.BrandId).Name;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BrandAdd(string name, string? country)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 40)
                TempData["Error"] = "Введите название марки (до 40 символов).";
            else if (_cars.AddBrand(name, country))
                TempData["Message"] = $"Марка «{name.Trim()}» добавлена.";
            else
                TempData["Error"] = "Такая марка уже есть.";
            return RedirectToAction(nameof(Cars));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BrandDelete(int id)
        {
            bool deleted = _cars.DeleteBrand(id);
            TempData[deleted ? "Message" : "Error"] = deleted
                ? "Марка удалена."
                : "Нельзя удалить марку, у которой есть автомобили.";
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
        public IActionResult SetStatus(int id, string status, string? comment, string? returnTo)
        {
            if (!BookingStatus.All.Contains(status)) return BadRequest();
            bool changed = _bookings.SetStatus(id, status, CurrentEmployeeId, comment?.Trim());
            if (changed)
                TempData["Message"] = $"Статус изменён на «{status}».";
            else
                TempData["Error"] = "Такой переход статуса недопустим.";
            return returnTo == "list"
                ? RedirectToAction(nameof(Bookings))
                : RedirectToAction(nameof(BookingDetails), new { id });
        }

        // ---------------- Обслуживание ----------------

        public IActionResult Maintenance()
        {
            return View(new MaintenanceViewModel
            {
                Records = _maintenance.GetAll(),
                Cars = _cars.GetAll().Where(c => c.IsActive).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MaintenanceAdd([Bind(Prefix = "Form")] MaintenanceForm form)
        {
            string? error = null;
            if (_cars.GetById(form.CarId) == null) error = "Выберите автомобиль.";
            else if (form.End.Date <= form.Start.Date) error = "Дата окончания должна быть позже даты начала.";
            else if (form.End.Date < DateTime.Today) error = "Нельзя запланировать работы в прошлом.";
            else if (!MaintenanceRecord.Kinds.Contains(form.Kind)) error = "Выберите вид работ.";

            if (error == null)
            {
                List<string>? conflicts = _maintenance.Insert(new MaintenanceRecord
                {
                    CarId = form.CarId,
                    StartDate = form.Start.Date,
                    EndDate = form.End.Date,
                    Kind = form.Kind,
                    Comment = form.Comment?.Trim() ?? "",
                    EmployeeId = CurrentEmployeeId
                });
                if (conflicts != null)
                    error = "На эти даты у автомобиля есть бронирования: " + string.Join(", ", conflicts) +
                            ". Перенесите работы или свяжитесь с клиентом.";
            }
            TempData[error == null ? "Message" : "Error"] = error ?? "Автомобиль поставлен на обслуживание — в эти дни его нельзя забронировать.";
            return RedirectToAction(nameof(Maintenance));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MaintenanceDelete(int id)
        {
            _maintenance.Delete(id);
            TempData["Message"] = "Запись об обслуживании удалена.";
            return RedirectToAction(nameof(Maintenance));
        }

        // ---------------- Клиенты ----------------

        public IActionResult Clients()
        {
            return View(_bookings.GetClients());
        }

        // ---------------- Справочники: пункты выдачи и скидки ----------------

        public IActionResult Directories()
        {
            return View(new DirectoriesViewModel
            {
                Branches = _directory.GetBranches(),
                DiscountRules = _directory.GetDiscountRules(),
                Services = _bookings.GetServices()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult BranchAdd(Branch branch)
        {
            if (string.IsNullOrWhiteSpace(branch.Name) || string.IsNullOrWhiteSpace(branch.Address))
                TempData["Error"] = "Укажите название и адрес пункта.";
            else if (_directory.AddBranch(branch))
                TempData["Message"] = $"Пункт «{branch.Name.Trim()}» добавлен.";
            else
                TempData["Error"] = "Пункт с таким названием уже есть.";
            return RedirectToAction(nameof(Directories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult BranchToggle(int id, bool active)
        {
            if (!active && _directory.GetBranches(onlyActive: true).Count(b => b.Id != id) == 0)
            {
                TempData["Error"] = "Нельзя закрыть последний работающий пункт выдачи.";
            }
            else
            {
                _directory.SetBranchActive(id, active);
                TempData["Message"] = active ? "Пункт снова принимает брони." : "Пункт закрыт для новых броней.";
            }
            return RedirectToAction(nameof(Directories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult DiscountSave(int minDays, decimal percent)
        {
            if (minDays < 1 || minDays > 365 || percent <= 0 || percent >= 100)
            {
                TempData["Error"] = "Порог — от 1 до 365 суток, скидка — от 0 до 100 %.";
            }
            else
            {
                _directory.SaveDiscountRule(minDays, percent);
                TempData["Message"] = "Правило скидки сохранено. Оно применяется к новым бронированиям.";
            }
            return RedirectToAction(nameof(Directories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult DiscountDelete(int id)
        {
            _directory.DeleteDiscountRule(id);
            TempData["Message"] = "Правило скидки удалено.";
            return RedirectToAction(nameof(Directories));
        }

        // ---------------- Сотрудники ----------------

        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult Employees()
        {
            return View(new EmployeesViewModel { Employees = _employees.GetAll(), CurrentId = CurrentEmployeeId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult EmployeeAdd([Bind(Prefix = "Form")] EmployeeForm form)
        {
            if (!EmployeeRole.All.Contains(form.Role)) ModelState.AddModelError("Form.Role", "Выберите роль");
            if (ModelState.IsValid)
            {
                var employee = new Employee { Login = form.Login, FullName = form.FullName, Role = form.Role };
                if (_employees.Insert(employee, form.Password))
                {
                    TempData["Message"] = $"Сотрудник {form.FullName.Trim()} добавлен.";
                    return RedirectToAction(nameof(Employees));
                }
                ModelState.AddModelError("Form.Login", "Этот логин уже занят");
            }
            form.Password = "";
            return View("Employees", new EmployeesViewModel
            {
                Employees = _employees.GetAll(), Form = form, CurrentId = CurrentEmployeeId ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = EmployeeRole.Admin)]
        public IActionResult EmployeeToggle(int id, bool active)
        {
            Employee? target = _employees.GetAll().FirstOrDefault(e => e.Id == id);
            if (target == null) return NotFound();
            if (!active && id == CurrentEmployeeId)
                TempData["Error"] = "Нельзя заблокировать собственную учётную запись.";
            else if (!active && target.Role == EmployeeRole.Admin && _employees.CountActiveAdmins() <= 1)
                TempData["Error"] = "Нельзя заблокировать последнего администратора.";
            else
            {
                _employees.SetActive(id, active);
                TempData["Message"] = active ? $"Доступ для {target.FullName} восстановлен." : $"{target.FullName} заблокирован(а).";
            }
            return RedirectToAction(nameof(Employees));
        }

        // ---------------- Проверка формы автомобиля ----------------

        private void ValidateCar(Car car)
        {
            if (!_cars.GetBrands().Any(b => b.Id == car.BrandId)) ModelState.AddModelError("Car.BrandId", "Выберите марку");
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
