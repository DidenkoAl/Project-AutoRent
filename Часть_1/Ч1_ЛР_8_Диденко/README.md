# Лабораторная работа 8 (часть 1). Модульное тестирование приложения

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Цель:** получить навыки модульного тестирования (MSTest) и разработки через тестирование.

> **Платформа.** WPF работает только на Windows, поэтому лабораторные выполнены на macOS на **Avalonia UI 11** (.NET 8): тот же язык разметки XAML, привязки данных и шаблон MVVM. Основные соответствия: `ListView` + `GridView` → `DataGrid`; `DatePicker` → `CalendarDatePicker`; `MessageBox` → свой класс `Helper/MessageBox` (в Avalonia нет стандартного); `ShowDialog() == true` → `await ShowDialog<bool>(this)`; `DialogResult = true` → `Close(true)`.
>
> **Предметная область** (вариант — тема итогового проекта «Аренда автомобилей»): `Car` — автомобиль (аналог `Person`), `Category` — класс автомобиля: эконом, комфорт, бизнес… (аналог `Role`), `CarDpo` — автомобиль с наименованием класса (аналог `PersonDPO`).

## 1. Пример из методички: `SolutionDemoBankAccount`
- `BankAccount` — библиотека с классом `Account` (владелец, баланс, `Credit`, `Debit`).
- `UnitTestBankAccount` — тесты `TestCreateAcccount`, `TestCredit`, `TestCreditWithAmountLessThanZero` (`[ExpectedException]`). По аналогии добавлено списание: `TestDebit`, `TestDebitWithAmountLessThanZero`, `TestDebitMoreThanBalance`, `TestDebitWholeBalance`.
```
cd SolutionDemoBankAccount
dotnet test
```

## 2. Тесты приложения «Прокат автомобилей»: `CarRentalSolution.sln`
- `CarRentalApp` — копия ЛР 7, в неё добавлены бизнес-правила:
  - `Helper/RentalCalculator` — стоимость аренды: посуточно, неполные сутки округляются вверх, скидка 5 % от 3 суток, 10 % от 7, 20 % от 30;
  - `Helper/CarValidator` — проверка данных автомобиля перед сохранением;
  - кнопка «Стоимость аренды» в окне «Автомобили».
- `CarRentalApp.Tests` — тесты MSTest:
  - `RentalCalculatorTests` — расчёт суток, границы скидок, стоимость, ошибочные данные;
  - `CarValidatorTests` — корректный автомобиль, пустая марка, нет класса, дата в будущем, отрицательная цена, `ShallowCopy`;
  - `CarRentalEntitiesTests` — модель данных EF Core на SQLite в памяти: начальные данные, `Include`, добавление записи, запрет удаления класса с автомобилями.
```
dotnet test CarRentalSolution.sln
```
Запуск приложения: `cd CarRentalApp && dotnet run`.
