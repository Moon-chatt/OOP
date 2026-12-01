# Проєкт C: Аеропорт

Лабораторна робота з ООП.
Частина A - відношення між класами (асоціація, агрегація, композиція, реалізація).
Частина B - успадкування, абстрактні класи, поліморфізм.
Частина C - делегати та події.

Автор: Ляшенко К.В., група 621п, Харківський авіаційний інститут.

## Предметна область
Аеропорт: термінали й виходи на посадку, авіарейси, літаки авіакомпанії, екіпаж, пасажири та квитки.

## Структура
- `AirportDomain` - класи предметної області.
- `AirportDomain.Tests` - unit-тести (MSTest).
- `AirportApp` - консольний додаток із меню (Program.cs).
- `docs` - діаграми класів (`fig1_structure`, `fig2_people`, `fig3_delegates`, `fig4_events` та діаграми частин A і B), протокол функціонального тестування меню (`functional_test_input.txt`, `functional_test_output.txt`) і `screenshots` - скріншоти консолі за блоками тестування.

## Що реалізовано в частині C

Делегати:
- власний делегат `PriceCalculator(decimal basePrice, SeatClass seatClass)`: правило розрахунку ціни квитка, його можна замінити для кожного рейсу (`Flight.PriceCalculator`);
- власний делегат `FlightStatusChangedHandler(Flight, FlightStatus, FlightStatus)`: тип події `StatusChanged`;
- `Predicate<Flight>`: `Airport.FindFlights`; `Predicate<Ticket>`: `Flight.GetTicketsWhere`; `Predicate<Aircraft>`: `Airline.GetAircraftWhere`;
- `Func<Flight, TKey>`: `Airport.SortFlights`;
- `Action<Ticket>`: `Flight.ForEachTicket`; `Action<Aircraft>`: `Airline.ForEachAircraft`;
- багатоадресні делегати (`+=`, `-=`): пункт меню 15.

Події:
- `Flight.StatusChanged` (власний делегат `FlightStatusChangedHandler`) - змінився статус рейсу;
- `Flight.TicketBooked` (`EventHandler<TicketEventArgs>`) - квиток заброньовано;
- `Flight.TicketCancelled` (`EventHandler<TicketEventArgs>`) - бронювання скасовано.

Меню:
- пункти 3, 5, 6 тепер показують повідомлення `[Подія] ...` (підписники подій);
- 15 - демонстрація делегатів;
- 16 - журнал подій, увімкнення/вимкнення сповіщень (підписка `+=` і відписка `-=`).

## Unit-тести
Усього: 248 тест-методів, 302 випадків (з урахуванням `DataRow`). Нові тест-класи частини C: `DelegatesTest`, `EventsTest`.

| Тест-клас | Методів | Випадків |
|---|---|---|
| AircraftTest | 13 | 27 |
| AirlineTest | 17 | 22 |
| AirportTest | 25 | 31 |
| CrewMemberTest | 17 | 24 |
| DelegatesTest | 30 | 30 |
| DotNetInterfacesTest | 16 | 16 |
| EventsTest | 23 | 23 |
| FlightTest | 42 | 52 |
| GateTest | 9 | 10 |
| InterfaceTest | 4 | 4 |
| PassengerTest | 19 | 26 |
| PersonTest | 14 | 14 |
| TerminalTest | 12 | 13 |
| TicketTest | 7 | 10 |

## Функціональне тестування
Головне меню (16 пунктів) перевірено за сценарієм `docs/functional_test_input.txt`; результат - `docs/functional_test_output.txt`. Скріншоти консолі по блоках: `docs/screenshots/` (16 файлів).

## Запуск
```
dotnet test
dotnet run --project AirportApp
dotnet run --project AirportApp < docs/functional_test_input.txt
```
