using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CarRentalApp.Data;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.View;
using Microsoft.EntityFrameworkCore;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления «Автомобили» на основе модели данных EF Core.
    /// Класс CarDpo больше не нужен: наименование класса берётся через
    /// навигационное свойство Car.Category.
    /// </summary>
    public class CarViewModel : INotifyPropertyChanged
    {
        private Car _selectedCar;

        public Car SelectedCar
        {
            get { return _selectedCar; }
            set
            {
                _selectedCar = value;
                OnPropertyChanged("SelectedCar");
                EditCar.RaiseCanExecuteChanged();
                DeleteCar.RaiseCanExecuteChanged();
                CalcRent.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Car> ListCar { get; set; }

        public CarViewModel()
        {
            ListCar = new ObservableCollection<Car>();
            ListCar = GetCars();
        }

        /// <summary>
        /// Загрузка автомобилей вместе с классом (Include — «жадная» загрузка связанных данных)
        /// </summary>
        private ObservableCollection<Car> GetCars()
        {
            using (var context = new CarRentalEntities())
            {
                var query = from car in context.Cars.Include(c => c.Category)
                            orderby car.Brand, car.ModelName
                            select car;
                if (query.Count() != 0)
                {
                    foreach (var c in query)
                        ListCar.Add(c);
                }
            }
            return ListCar;
        }

        private void Reload()
        {
            ListCar.Clear();
            ListCar = GetCars();
        }

        private static List<Category> LoadCategories()
        {
            using (var context = new CarRentalEntities())
            {
                return context.Categories.OrderBy(c => c.NameCategory).ToList();
            }
        }

        private static void ShowError(string text)
        {
            _ = MessageBox.Show(WindowHelper.GetActiveWindow(), text, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        #region AddCar
        private RelayCommand _addCar;

        public RelayCommand AddCar
        {
            get
            {
                return _addCar ??
                    (_addCar = new RelayCommand(async obj =>
                    {
                        Car newCar = new Car { ReleaseDate = DateTime.Today };
                        WindowNewCar wnCar = new WindowNewCar
                        {
                            Title = "Новый автомобиль",
                            DataContext = newCar
                        };
                        wnCar.CbCategory.ItemsSource = LoadCategories();
                        if (await wnCar.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            using (var context = new CarRentalEntities())
                            {
                                try
                                {
                                    Category category = (Category)wnCar.CbCategory.SelectedItem;
                                    newCar.CategoryId = category.Id;
                                    newCar.Category = null; // связь задаётся внешним ключом
                                    string error = CarValidator.Validate(newCar, DateTime.Today);
                                    if (error != null)
                                    {
                                        ShowError(error);
                                        return;
                                    }
                                    context.Cars.Add(newCar);
                                    context.SaveChanges();
                                    Reload();
                                }
                                catch (Exception ex)
                                {
                                    ShowError("\nОшибка добавления данных!\n" + ex.Message);
                                }
                            }
                        }
                    }, (obj) => true));
            }
        }
        #endregion

        #region EditCar
        private RelayCommand _editCar;

        public RelayCommand EditCar
        {
            get
            {
                return _editCar ??
                    (_editCar = new RelayCommand(async obj =>
                    {
                        Car editCar = SelectedCar;
                        Car tempCar = editCar.ShallowCopy();
                        WindowNewCar wnCar = new WindowNewCar
                        {
                            Title = "Редактирование данных автомобиля",
                            DataContext = tempCar
                        };
                        List<Category> categories = LoadCategories();
                        wnCar.CbCategory.ItemsSource = categories;
                        wnCar.CbCategory.SelectedItem = categories.FirstOrDefault(c => c.Id == tempCar.CategoryId);
                        if (await wnCar.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            using (var context = new CarRentalEntities())
                            {
                                try
                                {
                                    Car car = context.Cars.Find(editCar.Id);
                                    tempCar.CategoryId = ((Category)wnCar.CbCategory.SelectedItem).Id;
                                    string error = CarValidator.Validate(tempCar, DateTime.Today);
                                    if (error != null)
                                    {
                                        ShowError(error);
                                        return;
                                    }
                                    if (car != null)
                                    {
                                        Category category = (Category)wnCar.CbCategory.SelectedItem;
                                        car.CategoryId = category.Id;
                                        car.Brand = tempCar.Brand;
                                        car.ModelName = tempCar.ModelName;
                                        car.ReleaseDate = tempCar.ReleaseDate;
                                        car.PricePerDay = tempCar.PricePerDay;
                                        context.SaveChanges();
                                    }
                                    Reload();
                                }
                                catch (Exception ex)
                                {
                                    ShowError("\nОшибка редактирования данных!\n" + ex.Message);
                                }
                            }
                        }
                    }, (obj) => SelectedCar != null && ListCar.Count > 0));
            }
        }
        #endregion

        #region DeleteCar
        private RelayCommand _deleteCar;

        public RelayCommand DeleteCar
        {
            get
            {
                return _deleteCar ??
                    (_deleteCar = new RelayCommand(async obj =>
                    {
                        Car delCar = SelectedCar;
                        MessageBoxResult result = await MessageBox.Show(WindowHelper.GetActiveWindow(),
                            "Удалить данные по автомобилю: \n" + delCar.Brand + " " + delCar.ModelName,
                            "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                        if (result == MessageBoxResult.OK)
                        {
                            using (var context = new CarRentalEntities())
                            {
                                try
                                {
                                    Car car = context.Cars.Find(delCar.Id);
                                    if (car != null)
                                    {
                                        context.Cars.Remove(car);
                                        context.SaveChanges();
                                    }
                                    Reload();
                                }
                                catch (Exception ex)
                                {
                                    ShowError("\nОшибка удаления данных!\n" + ex.Message);
                                }
                            }
                        }
                    }, (obj) => SelectedCar != null && ListCar.Count > 0));
            }
        }
        #endregion

        #region CalcRent
        private RelayCommand _calcRent;

        /// <summary>
        /// расчёт стоимости аренды выбранного автомобиля (класс RentalCalculator)
        /// </summary>
        public RelayCommand CalcRent
        {
            get
            {
                return _calcRent ??
                    (_calcRent = new RelayCommand(async obj =>
                    {
                        Car car = SelectedCar;
                        string text = car.Brand + " " + car.ModelName + ", " +
                                      car.PricePerDay.ToString("N0") + " ₽ в сутки\n";
                        foreach (int days in new[] { 1, 3, 7, 30 })
                        {
                            text += "\n" + days + " сут.: " +
                                    RentalCalculator.GetCost(car.PricePerDay, days).ToString("N0") + " ₽" +
                                    " (скидка " + RentalCalculator.GetDiscountPercent(days) + " %)";
                        }
                        await MessageBox.Show(WindowHelper.GetActiveWindow(), text, "Стоимость аренды",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }, (obj) => SelectedCar != null && SelectedCar.PricePerDay > 0));
            }
        }
        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
