# Проєкт A: Аеропорт

Лабораторна робота з ООП. Тема: відношення між класами (асоціація, агрегація, композиція, реалізація).

Автор: Ляшенко К.В., група 611п, Харківський авіаційний інститут.

Репозиторій: https://github.com/Moon-chatt/OOP/tree/main/OOP_ProjectA_Liashenko

## Предметна область
Аеропорт: термінали й гейти, авіарейси, літаки авіакомпанії, екіпаж, пасажири та квитки.

## Структура
- `AirportDomain` - каркас предметної області (класи, інтерфейси, перелічення; тіла членів - `throw new NotImplementedException();`).
- `AirportDomain.Tests` - unit-тести (MSTest), написані за принципом TDD.
- `docs` - діаграми класів: `class_diagram_stage1` (виявлення класів і зв'язків), `class_diagram_stage2` (детальне проєктування); формати PNG і SVG.

## Відношення між класами
- Композиція: Airport ◆ Terminal, Terminal ◆ Gate, Flight ◆ Ticket.
- Агрегація: Airport ◇ Flight, Flight ◇ Aircraft, Flight ◇ CrewMember, Airline ◇ Aircraft.
- Асоціація: Flight → Airport (Origin, Destination), Passenger - Ticket.
- Реалізація: Flight : IBookable, IPrintable; Ticket : IPrintable; Passenger, CrewMember : IPerson.

## Unit-тести
Усього: 165 тест-методів, 219 випадків (з урахуванням `DataRow`).

| Тест-клас | Методів | Випадків |
|---|---|---|
| AircraftTest | 13 | 27 |
| AirlineTest | 17 | 22 |
| AirportTest | 25 | 31 |
| CrewMemberTest | 17 | 24 |
| FlightTest | 42 | 52 |
| GateTest | 9 | 10 |
| InterfaceTest | 4 | 4 |
| PassengerTest | 19 | 26 |
| TerminalTest | 12 | 13 |
| TicketTest | 7 | 10 |

## Запуск тестів
```
dotnet test
```
Усі тести мають мати статус failed, бо методи ще не реалізовані (TDD).
