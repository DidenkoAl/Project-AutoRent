using System;
using CarRentalApp.Model;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Проверка данных автомобиля перед сохранением.
    /// </summary>
    public static class CarValidator
    {
        public static string Validate(Car car, DateTime today)
        {
            if (car == null) return "Нет данных автомобиля";
            if (string.IsNullOrWhiteSpace(car.Brand)) return "Не указана марка";
            if (string.IsNullOrWhiteSpace(car.ModelName)) return "Не указана модель";
            if (car.CategoryId <= 0) return "Не выбран класс автомобиля";
            if (car.ReleaseDate > today) return "Дата выпуска не может быть в будущем";
            if (car.ReleaseDate.Year < 1990) return "Слишком старый автомобиль для проката";
            if (car.PricePerDay <= 0) return "Цена аренды должна быть больше нуля";
            return null; // ошибок нет
        }
    }
}
