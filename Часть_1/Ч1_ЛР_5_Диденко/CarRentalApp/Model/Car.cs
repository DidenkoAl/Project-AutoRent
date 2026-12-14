using System;
using CarRentalApp.ViewModel;

namespace CarRentalApp.Model
{
    /// <summary>
    /// Автомобиль автопарка (аналог класса Person из методички).
    /// </summary>
    public class Car
    {
        public int Id { get; set; }                 // код автомобиля
        public int CategoryId { get; set; }         // код класса автомобиля
        public string Brand { get; set; }           // марка
        public string ModelName { get; set; }       // модель
        public DateTime ReleaseDate { get; set; }   // дата выпуска
        public decimal PricePerDay { get; set; }    // стоимость аренды за сутки, руб.

        public Car() { }

        public Car(int id, int categoryId, string brand, string modelName,
            DateTime releaseDate, decimal pricePerDay)
        {
            this.Id = id;
            this.CategoryId = categoryId;
            this.Brand = brand;
            this.ModelName = modelName;
            this.ReleaseDate = releaseDate;
            this.PricePerDay = pricePerDay;
        }

        /// <summary>
        /// Формирование Car из CarDpo: наименование класса заменяется его кодом.
        /// </summary>
        public Car CopyFromCarDpo(CarDpo c)
        {
            CategoryViewModel vmCategory = new CategoryViewModel();
            int categoryId = 0;
            foreach (var r in vmCategory.ListCategory)
            {
                if (r.NameCategory == c.CategoryName)
                {
                    categoryId = r.Id;
                    break;
                }
            }
            if (categoryId != 0)
            {
                this.Id = c.Id;
                this.CategoryId = categoryId;
                this.Brand = c.Brand;
                this.ModelName = c.ModelName;
                this.ReleaseDate = c.ReleaseDate;
                this.PricePerDay = c.PricePerDay;
            }
            return this;
        }
    }
}
