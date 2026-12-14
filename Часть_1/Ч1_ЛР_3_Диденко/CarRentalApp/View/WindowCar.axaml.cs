using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.ViewModel;

namespace CarRentalApp.View
{
    /// <summary>
    /// Логика взаимодействия для WindowCar.axaml
    /// </summary>
    public partial class WindowCar : Window
    {
        public WindowCar()
        {
            InitializeComponent();
            CarViewModel vmCar = new CarViewModel();
            CategoryViewModel vmCategory = new CategoryViewModel();

            // ObservableCollection -> List, чтобы использовать метод Find()
            List<Category> categories = new List<Category>();
            foreach (Category c in vmCategory.ListCategory)
            {
                categories.Add(c);
            }

            // формирование коллекции для отображения: код класса заменяется наименованием
            ObservableCollection<CarDpo> cars = new ObservableCollection<CarDpo>();
            FindCategory finder;
            foreach (var car in vmCar.ListCar)
            {
                finder = new FindCategory(car.CategoryId);
                Category cat = categories.Find(new Predicate<Category>(finder.CategoryPredicate));
                cars.Add(new CarDpo
                {
                    Id = car.Id,
                    Category = cat != null ? cat.NameCategory : "не задан",
                    Brand = car.Brand,
                    ModelName = car.ModelName,
                    ReleaseDate = car.ReleaseDate,
                    PricePerDay = car.PricePerDay
                });
            }
            dgCar.ItemsSource = cars;
        }
    }
}
