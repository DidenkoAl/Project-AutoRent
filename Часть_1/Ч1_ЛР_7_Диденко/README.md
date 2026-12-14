# Лабораторная работа 7 (часть 1). Приложение, взаимодействующее с моделью данных EDM

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Задание:** создать модель данных EDM для приложения и изменить приложение для работы с ней; протестировать.

> **Платформа.** WPF работает только на Windows, поэтому лабораторные выполнены на macOS на **Avalonia UI 11** (.NET 8): тот же язык разметки XAML, привязки данных и шаблон MVVM. Основные соответствия: `ListView` + `GridView` → `DataGrid`; `DatePicker` → `CalendarDatePicker`; `MessageBox` → свой класс `Helper/MessageBox` (в Avalonia нет стандартного); `ShowDialog() == true` → `await ShowDialog<bool>(this)`; `DialogResult = true` → `Close(true)`.
>
> **Предметная область** (вариант — тема итогового проекта «Аренда автомобилей»): `Car` — автомобиль (аналог `Person`), `Category` — класс автомобиля: эконом, комфорт, бизнес… (аналог `Role`), `CarDpo` — автомобиль с наименованием класса (аналог `PersonDPO`).
>
> **EDM.** Entity Framework 6 с EDMX и SQL Server LocalDB есть только на Windows. Здесь используется **Entity Framework Core 8** (подход Code First, как в методичке) и база данных **SQLite** — файл `carrental.db` рядом с программой.

## Что сделано
- `Model/Category.cs` — коллекция `Cars`; `Model/Car.cs` — навигационное свойство `Category`. Класс `CarDpo` удалён: наименование класса берётся через `Car.Category.NameCategory`.
- `Data/CarRentalEntities.cs` — контекст модели (аналог `CompanyEntities`): `DbSet<Category> Categories`, `DbSet<Car> Cars`, ограничения полей, связь «один ко многим», начальные данные (`HasData`). Удалять класс, к которому привязаны автомобили, запрещено (`DeleteBehavior.Restrict`).
- База создаётся при запуске (`Database.EnsureCreated()`).
- `GetCategories()` / `GetCars()` — LINQ-запросы к базе (`Include` для загрузки класса); команды Add/Edit/Delete работают через `context.Add`, `Find`, `Remove` и `SaveChanges()`, после чего список перезагружается.

## Запуск
```
cd CarRentalApp
dotnet run
```
