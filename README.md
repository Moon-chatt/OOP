# ООП: практичні роботи

**Виконала:** Ляшенко К.В., група 621п, освітня програма 121 «Інженерія програмного забезпечення»

Предметна область робіт Lab-1 – Lab-7 – повербанк; кожна наступна робота розвиває попередню. Предметна область проєктів A, B, C – аеропорт; кожна частина розвиває попередню. Практична робота з LINQ виконана на даних про міжнародні футбольні матчі з 2010 року.

## Лабораторні роботи (Powerbank)

| Робота | Тема | Репозиторій |
|---|---|---|
| Lab-1 | Класи, об'єкти | [OOP_Lab1_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab1_Liashenko) |
| Lab-2 | Інкапсуляція, властивості | [OOP_Lab2_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab2_Liashenko) |
| Lab-3 | Конструктори, перевантаження (overloading) | [OOP_Lab3_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab3_Liashenko) |
| Lab-4 | Статичні поля, властивості, методи | [OOP_Lab4_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab4_Liashenko) |
| Lab-5 | Модульне тестування (unit testing) | [OOP_Lab5_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab5_Liashenko) |
| Lab-6 | Generics. Collections | [OOP_Lab6_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab6_Liashenko) |
| Lab-7 | Серіалізація / десеріалізація | [OOP_Lab7_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_Lab7_Liashenko) |

## Проєкт (Аеропорт)

| Частина | Тема | Репозиторій |
|---|---|---|
| Project A | Відношення між класами: асоціація, агрегація, композиція, реалізація (каркас із заглушками та TDD-тести) | [OOP_ProjectA_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_ProjectA_Liashenko) |
| Project B | Успадкування, абстрактні класи, поліморфізм, інтерфейси .NET, консольне меню | [OOP_ProjectB_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_ProjectB_Liashenko) |
| Project C | Делегати та події | [OOP_ProjectC_Liashenko](https://github.com/Moon-chatt/OOP/tree/main/OOP_ProjectC_Liashenko) |

## Практична робота (LINQ)

| Робота | Тема | Репозиторій |
|---|---|---|
| LINQ | Мова інтегрованих запитів (LINQ): 15 запитів до колекції футбольних матчів (C# та LINQPad) | [Linq_Liashenko_report](https://github.com/Moon-chatt/OOP/tree/main/Linq_Liashenko_report) |

## Загальні вимоги

- .NET SDK 10
- Visual Studio 2022/2026 або dotnet CLI
- LINQPad (для завдання 2 практичної роботи з LINQ)

## Запуск будь-якої роботи

```bash
dotnet run --project OOP_LabN_Liashenko
```

Для Lab-5, Lab-6, Lab-7 тести запускаються командою `dotnet test`.

## Запуск проєкту (Аеропорт)

```bash
cd OOP_ProjectX_Liashenko
dotnet test
dotnet run --project AirportApp
```

- **Project A:** застосунку немає, лише `dotnet test`; на цьому етапі всі тести мають завершуватися невдачею (методи – заглушки `NotImplementedException`).
- **Project B, C:** `dotnet test` і консольний додаток `AirportApp` (B – меню з 14 пунктів, C – з 16 пунктів). Сценарій функціонального тестування: `dotnet run --project AirportApp < docs/functional_test_input.txt`.

## Запуск практичної роботи (LINQ)

```bash
cd Linq_Liashenko_report
dotnet run --project Linq_Liashenko_report
```

- **Завдання 1:** консольний додаток виводить `Test value = 13049.`, потім результати Query 1 – Query 15. Еталонний вивід збережено у `output.txt`.
- **Завдання 2:** відкрити `Linq_Liashenko_report.linq` у LINQPad і натиснути Run (F5); дані беруться з `data/results_2010.json`.
