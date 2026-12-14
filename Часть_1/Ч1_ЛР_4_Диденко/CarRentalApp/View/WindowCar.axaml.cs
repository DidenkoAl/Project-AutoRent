using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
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
        private CarViewModel vmCar;
        private CategoryViewModel vmCategory;
        private ObservableCollection<CarDpo> carsDpo;
        private List<Category> categories;

        public WindowCar()
        {
            InitializeComponent();
            vmCar = new CarViewModel();
            vmCategory = new CategoryViewModel();
            categories = vmCategory.ListCategory.ToList();

            // данные для отображения автомобилей с наименованием класса
            carsDpo = new ObservableCollection<CarDpo>();
            foreach (var car in vmCar.ListCar)
            {
                CarDpo c = new CarDpo();
                c = c.CopyFromCar(car);
                carsDpo.Add(c);
            }
            dgCar.ItemsSource = carsDpo;
        }

        /// <summary>
        /// Добавление нового автомобиля
        /// </summary>
        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            WindowNewCar wnCar = new WindowNewCar
            {
                Title = "Новый автомобиль"
            };
            // формирование кода нового автомобиля
            int maxIdCar = vmCar.MaxId() + 1;
            CarDpo car = new CarDpo
            {
                Id = maxIdCar,
                ReleaseDate = DateTime.Today
            };
            wnCar.DataContext = car;
            wnCar.CbCategory.ItemsSource = categories;
            if (await wnCar.ShowDialog<bool>(this))
            {
                Category r = (Category)wnCar.CbCategory.SelectedItem;
                car.Category = r.NameCategory;
                carsDpo.Add(car);
                // добавление нового автомобиля в коллекцию ListCar<Car>
                Car c = new Car();
                c = c.CopyFromCarDpo(car);
                vmCar.ListCar.Add(c);
            }
        }

        /// <summary>
        /// Редактирование данных выбранного автомобиля
        /// </summary>
        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            WindowNewCar wnCar = new WindowNewCar
            {
                Title = "Редактирование данных автомобиля"
            };
            CarDpo carDpo = (CarDpo)dgCar.SelectedItem;
            CarDpo tempCarDpo; // временный объект для редактирования
            if (carDpo != null)
            {
                tempCarDpo = carDpo.ShallowCopy();
                wnCar.DataContext = tempCarDpo;
                wnCar.CbCategory.ItemsSource = categories;
                wnCar.CbCategory.SelectedItem = categories.Find(c => c.NameCategory == tempCarDpo.Category);
                if (await wnCar.ShowDialog<bool>(this))
                {
                    // перенос данных из временного объекта в объект отображения
                    Category r = (Category)wnCar.CbCategory.SelectedItem;
                    carDpo.Category = r.NameCategory;
                    carDpo.Brand = tempCarDpo.Brand;
                    carDpo.ModelName = tempCarDpo.ModelName;
                    carDpo.ReleaseDate = tempCarDpo.ReleaseDate;
                    carDpo.PricePerDay = tempCarDpo.PricePerDay;
                    dgCar.ItemsSource = null;
                    dgCar.ItemsSource = carsDpo;
                    // перенос данных из объекта отображения в класс Car
                    FindCar finder = new FindCar(carDpo.Id);
                    List<Car> listCar = vmCar.ListCar.ToList();
                    Car c = listCar.Find(new Predicate<Car>(finder.CarPredicate));
                    c = c.CopyFromCarDpo(carDpo);
                }
            }
            else
            {
                await MessageBox.Show(this, "Необходимо выбрать автомобиль для редактирования",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Удаление выбранного автомобиля
        /// </summary>
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            CarDpo car = (CarDpo)dgCar.SelectedItem;
            if (car != null)
            {
                MessageBoxResult result = await MessageBox.Show(this,
                    "Удалить данные по автомобилю: " + car.Brand + " " + car.ModelName,
                    "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result == MessageBoxResult.OK)
                {
                    carsDpo.Remove(car);
                    // удаление из коллекции ListCar<Car> по коду автомобиля
                    FindCar finder = new FindCar(car.Id);
                    Car c = vmCar.ListCar.ToList().Find(new Predicate<Car>(finder.CarPredicate));
                    if (c != null)
                    {
                        vmCar.ListCar.Remove(c);
                    }
                }
            }
            else
            {
                await MessageBox.Show(this, "Необходимо выбрать автомобиль для удаления",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
