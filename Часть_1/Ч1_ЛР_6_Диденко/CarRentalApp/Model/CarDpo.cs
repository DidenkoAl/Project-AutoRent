using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CarRentalApp.ViewModel;

namespace CarRentalApp.Model
{
    /// <summary>
    /// Класс отображения данных по автомобилю (с наименованием класса вместо кода).
    /// </summary>
    public class CarDpo : INotifyPropertyChanged
    {
        /// <summary>
        /// код автомобиля
        /// </summary>
        public int Id { get; set; }

        private string _categoryName;
        /// <summary>
        /// класс автомобиля
        /// </summary>
        public string CategoryName
        {
            get { return _categoryName; }
            set { _categoryName = value; OnPropertyChanged("CategoryName"); }
        }

        private string brand;
        /// <summary>
        /// марка
        /// </summary>
        public string Brand
        {
            get { return brand; }
            set { brand = value; OnPropertyChanged("Brand"); }
        }

        private string modelName;
        /// <summary>
        /// модель
        /// </summary>
        public string ModelName
        {
            get { return modelName; }
            set { modelName = value; OnPropertyChanged("ModelName"); }
        }

        private DateTime releaseDate;
        /// <summary>
        /// дата выпуска
        /// </summary>
        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set { releaseDate = value; OnPropertyChanged("ReleaseDate"); }
        }

        private decimal pricePerDay;
        /// <summary>
        /// стоимость аренды за сутки
        /// </summary>
        public decimal PricePerDay
        {
            get { return pricePerDay; }
            set { pricePerDay = value; OnPropertyChanged("PricePerDay"); }
        }

        public CarDpo() { }

        public CarDpo(int id, string categoryName, string brand, string modelName,
            DateTime releaseDate, decimal pricePerDay)
        {
            this.Id = id;
            this.CategoryName = categoryName;
            this.Brand = brand;
            this.ModelName = modelName;
            this.ReleaseDate = releaseDate;
            this.PricePerDay = pricePerDay;
        }

        /// <summary>
        /// Метод поверхностного копирования
        /// </summary>
        public CarDpo ShallowCopy()
        {
            return (CarDpo)this.MemberwiseClone();
        }

        /// <summary>
        /// Копирование данных из класса Car
        /// </summary>
        public CarDpo CopyFromCar(Car car)
        {
            CarDpo carDpo = new CarDpo();
            CategoryViewModel vmCategory = new CategoryViewModel();
            string category = string.Empty;
            foreach (var r in vmCategory.ListCategory)
            {
                if (r.Id == car.CategoryId)
                {
                    category = r.NameCategory;
                    break;
                }
            }
            // если класс был удалён, автомобиль всё равно отображается
            if (category == string.Empty)
            {
                category = "не задан";
            }
            carDpo.Id = car.Id;
            carDpo.CategoryName = category;
            carDpo.Brand = car.Brand;
            carDpo.ModelName = car.ModelName;
            carDpo.ReleaseDate = car.ReleaseDate;
            carDpo.PricePerDay = car.PricePerDay;
            return carDpo;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
