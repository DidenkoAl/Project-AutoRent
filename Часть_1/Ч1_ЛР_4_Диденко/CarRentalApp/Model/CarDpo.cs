using System;
using CarRentalApp.ViewModel;

namespace CarRentalApp.Model
{
    /// <summary>
    /// Класс для отображения автомобиля: вместо кода класса CategoryId
    /// содержит его наименование Category (аналог PersonDPO).
    /// </summary>
    public class CarDpo
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string Brand { get; set; }
        public string ModelName { get; set; }
        public DateTime ReleaseDate { get; set; }
        public decimal PricePerDay { get; set; }

        public CarDpo() { }

        public CarDpo(int id, string category, string brand, string modelName,
            DateTime releaseDate, decimal pricePerDay)
        {
            this.Id = id;
            this.Category = category;
            this.Brand = brand;
            this.ModelName = modelName;
            this.ReleaseDate = releaseDate;
            this.PricePerDay = pricePerDay;
        }

        public CarDpo ShallowCopy()
        {
            return (CarDpo)this.MemberwiseClone();
        }

        /// <summary>
        /// Формирование CarDpo из Car: код класса заменяется наименованием.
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
            if (category != string.Empty)
            {
                carDpo.Id = car.Id;
                carDpo.Category = category;
                carDpo.Brand = car.Brand;
                carDpo.ModelName = car.ModelName;
                carDpo.ReleaseDate = car.ReleaseDate;
                carDpo.PricePerDay = car.PricePerDay;
            }
            return carDpo;
        }
    }
}
