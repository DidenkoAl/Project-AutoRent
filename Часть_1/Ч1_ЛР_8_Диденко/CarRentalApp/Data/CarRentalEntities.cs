using System;
using System.IO;
using CarRentalApp.Model;
using Microsoft.EntityFrameworkCore;

namespace CarRentalApp.Data
{
    /// <summary>
    /// Контекст модели данных (аналог класса CompanyEntities, созданного мастером
    /// «Модель ADO.NET EDM» по технологии Code First). Вместо SQL Server LocalDB,
    /// которого нет на macOS, используется файл базы данных SQLite carrental.db.
    /// </summary>
    public class CarRentalEntities : DbContext
    {
        public static string DatabasePath => Path.Combine(AppContext.BaseDirectory, "carrental.db");

        public CarRentalEntities()
        {
        }

        /// <summary>
        /// Конструктор с параметрами подключения — используется в модульных тестах
        /// (база данных SQLite в оперативной памяти).
        /// </summary>
        public CarRentalEntities(DbContextOptions<CarRentalEntities> options) : base(options)
        {
        }

        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=" + DatabasePath + ";Foreign Keys=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.NameCategory).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Car>(entity =>
            {
                entity.Property(c => c.Brand).IsRequired().HasMaxLength(50);
                entity.Property(c => c.ModelName).IsRequired().HasMaxLength(50);
                // удалить класс, к которому привязаны автомобили, нельзя
                entity.HasOne(c => c.Category)
                      .WithMany(c => c.Cars)
                      .HasForeignKey(c => c.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // начальные данные (заполняются при создании базы)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, NameCategory = "Эконом" },
                new Category { Id = 2, NameCategory = "Комфорт" },
                new Category { Id = 3, NameCategory = "Бизнес" },
                new Category { Id = 4, NameCategory = "Кроссовер" },
                new Category { Id = 5, NameCategory = "Минивэн" });

            modelBuilder.Entity<Car>().HasData(
                new Car { Id = 1, CategoryId = 1, Brand = "Hyundai", ModelName = "Solaris", ReleaseDate = new DateTime(2021, 3, 15), PricePerDay = 2500 },
                new Car { Id = 2, CategoryId = 2, Brand = "Toyota", ModelName = "Camry", ReleaseDate = new DateTime(2022, 6, 1), PricePerDay = 4800 },
                new Car { Id = 3, CategoryId = 3, Brand = "Mercedes-Benz", ModelName = "E 200", ReleaseDate = new DateTime(2023, 2, 20), PricePerDay = 9500 },
                new Car { Id = 4, CategoryId = 4, Brand = "Haval", ModelName = "Jolion", ReleaseDate = new DateTime(2023, 9, 10), PricePerDay = 3900 },
                new Car { Id = 5, CategoryId = 1, Brand = "Kia", ModelName = "Rio", ReleaseDate = new DateTime(2020, 11, 5), PricePerDay = 2300 },
                new Car { Id = 6, CategoryId = 5, Brand = "Kia", ModelName = "Carnival", ReleaseDate = new DateTime(2022, 4, 12), PricePerDay = 7200 },
                new Car { Id = 7, CategoryId = 2, Brand = "Skoda", ModelName = "Octavia", ReleaseDate = new DateTime(2021, 8, 28), PricePerDay = 3600 });
        }
    }
}
