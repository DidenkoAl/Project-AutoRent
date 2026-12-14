using AutoRent.Data;
using AutoRent.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRepository _cars;

        public HomeController(CarRepository cars)
        {
            _cars = cars;
        }

        // Главная страница: поиск, классы автомобилей, популярные модели
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Categories = _cars.GetCategories(),
                Popular = _cars.GetPopular(6),
                Start = DateTime.Today.AddDays(1),
                End = DateTime.Today.AddDays(4)
            };
            return View(model);
        }

        // Условия аренды
        public IActionResult Terms()
        {
            return View();
        }

        public IActionResult Error(int? code)
        {
            ViewBag.Code = code ?? 500;
            return View();
        }
    }
}
