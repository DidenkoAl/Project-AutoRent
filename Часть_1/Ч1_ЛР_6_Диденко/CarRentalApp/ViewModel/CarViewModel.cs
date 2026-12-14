using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.View;
using Newtonsoft.Json;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления для окна «Автомобили».
    /// </summary>
    public class CarViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// место хранения json-данных по автомобилям
        /// </summary>
        readonly string path = DataPath.Get("CarData.json");

        /// <summary>
        /// даты в json хранятся в привычном виде 15.03.2021
        /// </summary>
        static readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            DateFormatString = "dd.MM.yyyy",
            Culture = CultureInfo.InvariantCulture,
            Formatting = Formatting.Indented
        };

        public string Error { get; set; }

        string _jsonCars = String.Empty;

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
            ListCar = LoadCar();
            ListCarDpo = GetListCarDpo();
        }

        /// <summary>
        /// Загрузка данных по автомобилям из json-файла
        /// </summary>
        public ObservableCollection<Car> LoadCar()
        {
            try
            {
                _jsonCars = File.ReadAllText(path);
            }
            catch (IOException e)
            {
                Error = "Ошибка чтения json файла\n" + e.Message;
                return new ObservableCollection<Car>();
            }
            return JsonConvert.DeserializeObject<ObservableCollection<Car>>(_jsonCars, jsonSettings)
                   ?? new ObservableCollection<Car>();
        }

        /// <summary>
        /// Сохранение данных по автомобилям в json-файле
        /// </summary>
        private void SaveChanges(ObservableCollection<Car> listCar)
        {
            var jsonCar = JsonConvert.SerializeObject(listCar, jsonSettings);
            try
            {
                using (StreamWriter writer = File.CreateText(path))
                {
                    writer.Write(jsonCar);
                }
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла\n" + e.Message;
            }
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
                            SaveChanges(ListCar);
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
                            SaveChanges(ListCar);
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
                                SaveChanges(ListCar);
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
