using AutoRent.Data;
using AutoRent.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRepository _cars;
        private readonly DirectoryRepository _directory;

        public HomeController(CarRepository cars, DirectoryRepository directory)
        {
            _cars = cars;
            _directory = directory;
        }

        // Главная страница: поиск, классы автомобилей, популярные модели
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Categories = _cars.GetCategories(),
                Popular = _cars.GetPopular(6),
                TopDiscount = _directory.GetDiscountRules().OrderByDescending(r => r.Percent).FirstOrDefault(),
                Start = DateTime.Today.AddDays(1),
                End = DateTime.Today.AddDays(4)
            };
            return View(model);
        }

        // Условия аренды: скидки и пункты выдачи берутся из справочников
        public IActionResult Terms()
        {
            return View(new DirectoriesViewModel
            {
                Branches = _directory.GetBranches(onlyActive: true),
                DiscountRules = _directory.GetDiscountRules()
            });
        }

        public IActionResult Error(int? code)
        {
            ViewBag.Code = code ?? 500;
            return View();
        }
    }
}
