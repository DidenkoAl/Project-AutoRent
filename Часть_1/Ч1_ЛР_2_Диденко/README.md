# Лабораторная работа 2 (часть 1). Разработка представления данных по моделям

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Задание:** разработать представление для классов модели данных, протестировать отображение данных, выводить данные внешних классов, а не коды.

> **Платформа.** WPF работает только на Windows, поэтому лабораторные выполнены на macOS на **Avalonia UI 11** (.NET 8): тот же язык разметки XAML, привязки данных и шаблон MVVM. Основные соответствия: `ListView` + `GridView` → `DataGrid`; `DatePicker` → `CalendarDatePicker`; `MessageBox` → свой класс `Helper/MessageBox` (в Avalonia нет стандартного); `ShowDialog() == true` → `await ShowDialog<bool>(this)`; `DialogResult = true` → `Close(true)`.
>
> **Предметная область** (вариант — тема итогового проекта «Аренда автомобилей»): `Car` — автомобиль (аналог `Person`), `Category` — класс автомобиля: эконом, комфорт, бизнес… (аналог `Role`), `CarDpo` — автомобиль с наименованием класса (аналог `PersonDPO`).

## Что сделано
- В окнах `WindowCar` и `WindowCategory` таблица `DataGrid` со столбцами, привязанными к свойствам (`Binding`) — аналог `DisplayMemberBinding` у `GridViewColumn`.
- `Helper/FindCategory.cs` — предикат поиска класса по коду (аналог `FindRole`).
- `Model/CarDpo.cs` — класс для отображения: вместо `CategoryId` содержит наименование класса.
- В `WindowCar` коллекция `CarDpo` формируется через `List<Category>.Find(new Predicate<Category>(...))`, так в списке видно «Комфорт», а не «2».
- Форматирование даты `dd.MM.yyyy` и цены через `StringFormat`.

## Запуск
```
cd CarRentalApp
dotnet run
```
