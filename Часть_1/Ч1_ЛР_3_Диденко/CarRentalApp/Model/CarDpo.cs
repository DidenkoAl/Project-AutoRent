using System;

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
    }
}
