# Лабораторная работа 1 (часть 1). Разработка моделей данных

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Цель:** создать в проекте модели данных.

> **Платформа.** WPF работает только на Windows, поэтому лабораторные выполнены на macOS на **Avalonia UI 11** (.NET 8): тот же язык разметки XAML, привязки данных и шаблон MVVM. Основные соответствия: `ListView` + `GridView` → `DataGrid`; `DatePicker` → `CalendarDatePicker`; `MessageBox` → свой класс `Helper/MessageBox` (в Avalonia нет стандартного); `ShowDialog() == true` → `await ShowDialog<bool>(this)`; `DialogResult = true` → `Close(true)`.
>
> **Предметная область** (вариант — тема итогового проекта «Аренда автомобилей»): `Car` — автомобиль (аналог `Person`), `Category` — класс автомобиля: эконом, комфорт, бизнес… (аналог `Role`), `CarDpo` — автомобиль с наименованием класса (аналог `PersonDPO`).

## Что сделано
- Проект `CarRentalApp` с папками `Model`, `View`, `ViewModel`.
- `Model/Car.cs`, `Model/Category.cs` — классы предметной области (код, код класса, марка, модель, дата выпуска, цена за сутки; код и наименование класса).
- `ViewModel/CarViewModel.cs`, `ViewModel/CategoryViewModel.cs` — коллекции `ObservableCollection<Car>` и `ObservableCollection<Category>` с начальными данными.
- `View/WindowCar`, `View/WindowCategory` — шаблоны экранных форм.
- `MainWindow` — главное окно с меню «Автомобили» и «Классы автомобилей», открывающим формы.

## Запуск
```
cd CarRentalApp
dotnet run
```
