# Лабораторная работа 5 (часть 1). Разработка приложений по технологии MVVM

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Задание:** создать модель команд и применить её в приложении; создать словарь ресурсов и использовать его; протестировать.

> **Платформа.** WPF работает только на Windows, поэтому лабораторные выполнены на macOS на **Avalonia UI 11** (.NET 8): тот же язык разметки XAML, привязки данных и шаблон MVVM. Основные соответствия: `ListView` + `GridView` → `DataGrid`; `DatePicker` → `CalendarDatePicker`; `MessageBox` → свой класс `Helper/MessageBox` (в Avalonia нет стандартного); `ShowDialog() == true` → `await ShowDialog<bool>(this)`; `DialogResult = true` → `Close(true)`.
>
> **Предметная область** (вариант — тема итогового проекта «Аренда автомобилей»): `Car` — автомобиль (аналог `Person`), `Category` — класс автомобиля: эконом, комфорт, бизнес… (аналог `Role`), `CarDpo` — автомобиль с наименованием класса (аналог `PersonDPO`).

## Что сделано
- `Category` и `CarDpo` реализуют `INotifyPropertyChanged`, представление обновляется само.
- `Helper/RelayCommand.cs` — команда (`ICommand`) с методами `Execute`/`CanExecute`. В Avalonia нет `CommandManager.RequerySuggested`, поэтому доступность кнопок обновляется методом `RaiseCanExecuteChanged()` при смене выделенной строки.
- `CategoryViewModel`: `SelectedCategory`, команды `AddCategory`, `EditCategory`, `DeleteCategory`. `CarViewModel`: `SelectedCarDpo`, `ListCarDpo`, команды `AddCar`, `EditCar`, `DeleteCar`. «Редактировать» и «Удалить» неактивны, пока строка не выбрана.
- В коде окон осталась только инициализация: `DataContext = new CategoryViewModel();`. Кнопки связаны с командами через `Command="{Binding AddCategory}"`, таблица — через `ItemsSource` и `SelectedItem`.
- **Словарь ресурсов** `DictionaryApp.axaml` (цвета, высота и отступы кнопок) подключён в `App.axaml` через `MergedDictionaries`. Стиль кнопок `StylesApp.axaml`: в WPF это `Style x:Key="ButtonMenu"`, в Avalonia — `Style Selector="Button.menu"` и у кнопок `Classes="menu"`.

## Запуск
```
cd CarRentalApp
dotnet run
```
