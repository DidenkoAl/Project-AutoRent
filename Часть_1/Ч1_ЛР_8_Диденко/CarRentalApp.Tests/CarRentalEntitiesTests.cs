using System;
using System.Linq;
using CarRentalApp.Data;
using CarRentalApp.Model;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CarRentalApp.Tests
{
    /// <summary>
    /// Тесты модели данных (EF Core) на базе SQLite в оперативной памяти:
    /// каждый тест получает новую чистую базу с начальными данными.
    /// </summary>
    [TestClass]
    public class CarRentalEntitiesTests
    {
        private SqliteConnection _connection;
        private DbContextOptions<CarRentalEntities> _options;

        [TestInitialize]
        public void Init()
        {
            _connection = new SqliteConnection("DataSource=:memory:;Foreign Keys=True");
            _connection.Open();
            _options = new DbContextOptionsBuilder<CarRentalEntities>().UseSqlite(_connection).Options;
            using (var context = new CarRentalEntities(_options))
            {
                context.Database.EnsureCreated();
            }
        }

        [TestCleanup]
        public void Cleanup()
        {
            _connection.Dispose();
        }

        [TestMethod]
        public void SeedData_IsLoaded()
        {
            using var context = new CarRentalEntities(_options);
            Assert.AreEqual(5, context.Categories.Count());
            Assert.AreEqual(7, context.Cars.Count());
        }

        [TestMethod]
        public void Include_LoadsCategoryName()
        {
            using var context = new CarRentalEntities(_options);
            Car camry = context.Cars.Include(c => c.Category).Single(c => c.ModelName == "Camry");
            Assert.AreEqual("Комфорт", camry.Category.NameCategory);
        }

        [TestMethod]
        public void AddCar_GetsNewId()
        {
            using (var context = new CarRentalEntities(_options))
            {
                context.Cars.Add(new Car
                {
                    CategoryId = 1,
                    Brand = "Lada",
                    ModelName = "Vesta",
                    ReleaseDate = new DateTime(2024, 1, 10),
                    PricePerDay = 2100
                });
                context.SaveChanges();
            }
            using (var context = new CarRentalEntities(_options))
            {
                Car vesta = context.Cars.Single(c => c.ModelName == "Vesta");
                Assert.IsTrue(vesta.Id > 7);
                Assert.AreEqual(8, context.Cars.Count());
            }
        }

        [TestMethod]
        public void DeleteCategoryWithCars_IsForbidden()
        {
            using var context = new CarRentalEntities(_options);
            Category economy = context.Categories.Single(c => c.NameCategory == "Эконом");
            context.Categories.Remove(economy);
            Assert.ThrowsException<DbUpdateException>(() => context.SaveChanges());
        }

        [TestMethod]
        public void DeleteEmptyCategory_IsAllowed()
        {
            using (var context = new CarRentalEntities(_options))
            {
                context.Categories.Add(new Category { NameCategory = "Электромобиль" });
                context.SaveChanges();
            }
            using (var context = new CarRentalEntities(_options))
            {
                Category electric = context.Categories.Single(c => c.NameCategory == "Электромобиль");
                context.Categories.Remove(electric);
                context.SaveChanges();
                Assert.AreEqual(5, context.Categories.Count());
            }
        }
    }
}
