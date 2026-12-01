# Проєкт B: Аеропорт

Лабораторна робота з ООП.
Частина A - відношення між класами (асоціація, агрегація, композиція, реалізація).
Частина B - успадкування, абстрактні класи, поліморфізм.

Автор: Ляшенко К.В., група 621п, Харківський авіаційний інститут.

## Предметна область
Аеропорт: термінали й виходи на посадку, авіарейси, літаки авіакомпанії, екіпаж, пасажири та квитки.

## Структура
- `AirportDomain` - класи предметної області.
- `AirportDomain.Tests` - unit-тести (MSTest).
- `AirportApp` - консольний додаток із меню (Program.cs).
- `docs` - діаграми класів (`class_diagram_stage1`, `class_diagram_stage2`, `class_diagram_partB`), протокол функціонального тестування меню (`functional_test_input.txt`, `functional_test_output.txt`) і `screenshots` - скріншоти консолі за блоками тестування.

## Що реалізовано в частині B
- Абстрактний клас `Person` (абстрактні властивості `Category`, `MinAge`, віртуальний метод `PrintToDisplay()`); від нього успадковуються `Passenger` і `CrewMember`.
- Інтерфейси .NET: `ICloneable` і `IComparable<Aircraft>` (Aircraft), `IComparable<Flight>` (Flight), `IComparable<Ticket>` (Ticket), `IEnumerable<Aircraft>` (Airline).
- Множинна реалізація інтерфейсів: `Flight : IBookable, IPrintable, IComparable<Flight>`.
- Поліморфізм: віртуальний/перевизначений метод `PrintToDisplay()` у класах-нащадках `Person`; змінні типів `Person`, `IPrintable`, `IBookable`, `ICloneable`.

## Unit-тести
Усього: 195 тест-методів, 249 випадків (з урахуванням `DataRow`).

| Тест-клас | Методів | Випадків |
|---|---|---|
| AircraftTest | 13 | 27 |
| AirlineTest | 17 | 22 |
| AirportTest | 25 | 31 |
| CrewMemberTest | 17 | 24 |
| DotNetInterfacesTest | 16 | 16 |
| FlightTest | 42 | 52 |
| GateTest | 9 | 10 |
| InterfaceTest | 4 | 4 |
| PassengerTest | 19 | 26 |
| PersonTest | 14 | 14 |
| TerminalTest | 12 | 13 |
| TicketTest | 7 | 10 |

## Функціональне тестування
Головне меню (14 пунктів) перевірено за сценарієм `docs/functional_test_input.txt`; результат - `docs/functional_test_output.txt`. Скріншоти консолі по блоках: `docs/screenshots/` (12 файлів).

## Запуск
```
dotnet test
dotnet run --project AirportApp
dotnet run --project AirportApp < docs/functional_test_input.txt
```
