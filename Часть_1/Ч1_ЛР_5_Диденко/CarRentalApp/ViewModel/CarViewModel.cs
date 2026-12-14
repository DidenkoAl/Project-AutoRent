using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.View;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления для окна «Автомобили».
    /// </summary>
    public class CarViewModel : INotifyPropertyChanged
    {
        private CarDpo selectedCarDpo;

        /// <summary>
        /// выделенный в списке автомобиль
        /// </summary>
        public CarDpo SelectedCarDpo
        {
            get { return selectedCarDpo; }
            set
            {
                selectedCarDpo = value;
                OnPropertyChanged("SelectedCarDpo");
                EditCar.RaiseCanExecuteChanged();
                DeleteCar.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// коллекция данных по автомобилям
        /// </summary>
        public ObservableCollection<Car> ListCar { get; set; } = new ObservableCollection<Car>();

        /// <summary>
        /// коллекция для отображения (с наименованием класса)
        /// </summary>
        public ObservableCollection<CarDpo> ListCarDpo { get; set; } = new ObservableCollection<CarDpo>();

        public CarViewModel()
        {
            this.ListCar.Add(new Car { Id = 1, CategoryId = 1, Brand = "Hyundai", ModelName = "Solaris",
                ReleaseDate = new DateTime(2021, 03, 15), PricePerDay = 2500 });
            this.ListCar.Add(new Car { Id = 2, CategoryId = 2, Brand = "Toyota", ModelName = "Camry",
                ReleaseDate = new DateTime(2022, 06, 01), PricePerDay = 4800 });
            this.ListCar.Add(new Car { Id = 3, CategoryId = 3, Brand = "Mercedes-Benz", ModelName = "E 200",
                ReleaseDate = new DateTime(2023, 02, 20), PricePerDay = 9500 });
            this.ListCar.Add(new Car { Id = 4, CategoryId = 4, Brand = "Haval", ModelName = "Jolion",
                ReleaseDate = new DateTime(2023, 09, 10), PricePerDay = 3900 });
            this.ListCar.Add(new Car { Id = 5, CategoryId = 1, Brand = "Kia", ModelName = "Rio",
                ReleaseDate = new DateTime(2020, 11, 05), PricePerDay = 2300 });
            ListCarDpo = GetListCarDpo();
        }

        /// <summary>
        /// Формирование коллекции CarDpo из коллекции Car
        /// </summary>
        public ObservableCollection<CarDpo> GetListCarDpo()
        {
            foreach (var car in ListCar)
            {
                CarDpo c = new CarDpo();
                c = c.CopyFromCar(car);
                ListCarDpo.Add(c);
            }
            return ListCarDpo;
        }

        /// <summary>
        /// Нахождение максимального Id
        /// </summary>
        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListCar)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
            }
            return max;
        }

        #region AddCar
        private RelayCommand addCar;

        /// <summary>
        /// добавление автомобиля
        /// </summary>
        public RelayCommand AddCar
        {
            get
            {
                return addCar ??
                    (addCar = new RelayCommand(async obj =>
                    {
                        WindowNewCar wnCar = new WindowNewCar
                        {
                            Title = "Новый автомобиль"
                        };
                        // формирование кода нового автомобиля
                        int maxIdCar = MaxId() + 1;
                        CarDpo car = new CarDpo
                        {
                            Id = maxIdCar,
                            ReleaseDate = DateTime.Today
                        };
                        wnCar.DataContext = car;
                        wnCar.CbCategory.ItemsSource = new CategoryViewModel().ListCategory;
                        if (await wnCar.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            Category r = (Category)wnCar.CbCategory.SelectedItem;
                            car.CategoryName = r.NameCategory;
                            ListCarDpo.Add(car);
                            // добавление нового автомобиля в коллекцию ListCar<Car>
                            Car c = new Car();
                            c = c.CopyFromCarDpo(car);
                            ListCar.Add(c);
                            SelectedCarDpo = car;
                        }
                    },
                    (obj) => true));
            }
        }
        #endregion

        #region EditCar
        private RelayCommand editCar;

        /// <summary>
        /// редактирование данных автомобиля
        /// </summary>
        public RelayCommand EditCar
        {
            get
            {
                return editCar ??
                    (editCar = new RelayCommand(async obj =>
                    {
                        WindowNewCar wnCar = new WindowNewCar()
                        {
                            Title = "Редактирование данных автомобиля",
                        };
                        CarDpo carDpo = SelectedCarDpo;
                        CarDpo tempCar = carDpo.ShallowCopy();
                        wnCar.DataContext = tempCar;
                        List<Category> categories = new CategoryViewModel().ListCategory.ToList();
                        wnCar.CbCategory.ItemsSource = categories;
                        wnCar.CbCategory.SelectedItem = categories.Find(c => c.NameCategory == tempCar.CategoryName);
                        if (await wnCar.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            // перенос данных из временного объекта в объект отображения
                            Category r = (Category)wnCar.CbCategory.SelectedItem;
                            carDpo.CategoryName = r.NameCategory;
                            carDpo.Brand = tempCar.Brand;
                            carDpo.ModelName = tempCar.ModelName;
                            carDpo.ReleaseDate = tempCar.ReleaseDate;
                            carDpo.PricePerDay = tempCar.PricePerDay;
                            // перенос данных из объекта отображения в класс Car
                            FindCar finder = new FindCar(carDpo.Id);
                            List<Car> listCar = ListCar.ToList();
                            Car p = listCar.Find(new Predicate<Car>(finder.CarPredicate));
                            p = p.CopyFromCarDpo(carDpo);
                        }
                    }, (obj) => SelectedCarDpo != null && ListCarDpo.Count > 0));
            }
        }
        #endregion

        #region DeleteCar
        private RelayCommand deleteCar;

        /// <summary>
        /// удаление данных автомобиля
        /// </summary>
        public RelayCommand DeleteCar
        {
            get
            {
                return deleteCar ??
                    (deleteCar = new RelayCommand(async obj =>
                    {
                        CarDpo car = SelectedCarDpo;
                        MessageBoxResult result = await MessageBox.Show(WindowHelper.GetActiveWindow(),
                            "Удалить данные по автомобилю: \n" + car.Brand + " " + car.ModelName,
                            "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                        if (result == MessageBoxResult.OK)
                        {
                            // удаление данных в списке отображения данных
                            ListCarDpo.Remove(car);
                            // удаление данных в списке классов ListCar<Car> (поиск по коду)
                            Car c = ListCar.FirstOrDefault(x => x.Id == car.Id);
                            if (c != null)
                            {
                                ListCar.Remove(c);
                            }
                        }
                    }, (obj) => SelectedCarDpo != null && ListCarDpo.Count > 0));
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
