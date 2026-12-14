using System;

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
    }
}
