using System;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CarRentalApp.Tests
{
    [TestClass]
    public class CarValidatorTests
    {
        private static readonly DateTime Today = new DateTime(2026, 11, 19);

        private static Car ValidCar() => new Car
        {
            Id = 1,
            CategoryId = 2,
            Brand = "Toyota",
            ModelName = "Camry",
            ReleaseDate = new DateTime(2022, 6, 1),
            PricePerDay = 4800
        };

        [TestMethod]
        public void Validate_ValidCar_ReturnsNull()
        {
            Assert.IsNull(CarValidator.Validate(ValidCar(), Today));
        }

        [TestMethod]
        public void Validate_EmptyBrand()
        {
            Car car = ValidCar();
            car.Brand = "  ";
            Assert.AreEqual("Не указана марка", CarValidator.Validate(car, Today));
        }

        [TestMethod]
        public void Validate_NoCategory()
        {
            Car car = ValidCar();
            car.CategoryId = 0;
            Assert.IsNotNull(CarValidator.Validate(car, Today));
        }

        [TestMethod]
        public void Validate_FutureReleaseDate()
        {
            Car car = ValidCar();
            car.ReleaseDate = Today.AddDays(1);
            Assert.AreEqual("Дата выпуска не может быть в будущем", CarValidator.Validate(car, Today));
        }

        [TestMethod]
        public void Validate_NegativePrice()
        {
            Car car = ValidCar();
            car.PricePerDay = -100;
            Assert.IsNotNull(CarValidator.Validate(car, Today));
        }

        [TestMethod]
        public void ShallowCopy_CreatesIndependentObject()
        {
            Car car = ValidCar();
            Car copy = car.ShallowCopy();
            copy.Brand = "Kia";
            Assert.AreEqual("Toyota", car.Brand);
            Assert.AreEqual(car.Id, copy.Id);
        }
    }
}
