# ООП: практичні роботи

**Виконала:** Ляшенко К.В., група 621п, освітня програма 121 «Інженерія програмного забезпечення»

Предметна область робіт Lab-1 – Lab-7 – повербанк; кожна наступна робота розвиває попередню.
Предметна область проєктів A, B, C – аеропорт; кожна частина розвиває попередню.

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

## Загальні вимоги

- .NET SDK 10
- Visual Studio 2022/2026 або `dotnet` CLI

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

- Project A: застосунку немає, лише `dotnet test`; на цьому етапі всі тести мають завершуватися невдачею (методи – заглушки `NotImplementedException`).
- Project B, C: `dotnet test` і консольний додаток `AirportApp` (B – меню з 14 пунктів, C – з 16 пунктів). Сценарій функціонального тестування: `dotnet run --project AirportApp < docs/functional_test_input.txt`.
