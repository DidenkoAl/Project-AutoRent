# Лабораторная работа 6 (часть 1). Приложение, взаимодействующее с данными в формате JSON

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Задание:** создать json-файлы с данными приложения и изменить приложение для работы с ними; протестировать.

> **Платформа.** WPF работает только на Windows, поэтому лабораторные выполнены на macOS на **Avalonia UI 11** (.NET 8): тот же язык разметки XAML, привязки данных и шаблон MVVM. Основные соответствия: `ListView` + `GridView` → `DataGrid`; `DatePicker` → `CalendarDatePicker`; `MessageBox` → свой класс `Helper/MessageBox` (в Avalonia нет стандартного); `ShowDialog() == true` → `await ShowDialog<bool>(this)`; `DialogResult = true` → `Close(true)`.
>
> **Предметная область** (вариант — тема итогового проекта «Аренда автомобилей»): `Car` — автомобиль (аналог `Person`), `Category` — класс автомобиля: эконом, комфорт, бизнес… (аналог `Role`), `CarDpo` — автомобиль с наименованием класса (аналог `PersonDPO`).

## Что сделано
- `DataModels/CategoryData.json`, `DataModels/CarData.json` — данные по классам и автомобилям.
- `CategoryViewModel.LoadCategory()` и `CarViewModel.LoadCar()` — чтение (`File.ReadAllText`) и десериализация (`JsonConvert.DeserializeObject`, пакет Newtonsoft.Json).
- `SaveChanges()` — сериализация (`JsonConvert.SerializeObject`) и запись через `StreamWriter` после каждого добавления, редактирования и удаления. Ошибки записи попадают в свойство `Error`.
- Дата хранится в json в виде `15.03.2021` (`DateFormatString = "dd.MM.yyyy"`), поэтому тип свойства менять на string не нужно.
- `Helper/DataPath.cs` — путь к файлам определяется автоматически (в методичке он абсолютный `C:\Users\...`), изменения сохраняются в json-файлы проекта.
- Если класс удалён, автомобиль показывается с классом «не задан».

## Запуск
```
cd CarRentalApp
dotnet run
```
После изменений данных откройте `DataModels/*.json` — там будут новые записи.
