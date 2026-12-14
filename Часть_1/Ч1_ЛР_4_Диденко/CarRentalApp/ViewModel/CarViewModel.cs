using System;
using System.Collections.ObjectModel;
using CarRentalApp.Model;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления: коллекция автомобилей автопарка.
    /// </summary>
    public class CarViewModel
    {
        public ObservableCollection<Car> ListCar { get; set; } = new ObservableCollection<Car>();

        public CarViewModel()
        {
            this.ListCar.Add(new Car
            {
                Id = 1,
                CategoryId = 1,
                Brand = "Hyundai",
                ModelName = "Solaris",
                ReleaseDate = new DateTime(2021, 03, 15),
                PricePerDay = 2500
            });
            this.ListCar.Add(new Car
            {
                Id = 2,
                CategoryId = 2,
                Brand = "Toyota",
                ModelName = "Camry",
                ReleaseDate = new DateTime(2022, 06, 01),
                PricePerDay = 4800
            });
            this.ListCar.Add(new Car
            {
                Id = 3,
                CategoryId = 3,
                Brand = "Mercedes-Benz",
                ModelName = "E 200",
                ReleaseDate = new DateTime(2023, 02, 20),
                PricePerDay = 9500
            });
            this.ListCar.Add(new Car
            {
                Id = 4,
                CategoryId = 4,
                Brand = "Haval",
                ModelName = "Jolion",
                ReleaseDate = new DateTime(2023, 09, 10),
                PricePerDay = 3900
            });
            this.ListCar.Add(new Car
            {
                Id = 5,
                CategoryId = 1,
                Brand = "Kia",
                ModelName = "Rio",
                ReleaseDate = new DateTime(2020, 11, 05),
                PricePerDay = 2300
            });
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
    }
}
