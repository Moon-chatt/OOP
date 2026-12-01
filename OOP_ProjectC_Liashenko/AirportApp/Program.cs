using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const string DateTimeFormat = "dd.MM.yyyy HH:mm";
const string DateFormat = "dd.MM.yyyy";

Airline airline = new Airline("Polissia Sky", "PS");
List<Airport> airports = new List<Airport>();
List<Flight> flights = new List<Flight>();
List<Passenger> passengers = new List<Passenger>();
List<CrewMember> crewMembers = new List<CrewMember>();
List<string> journal = new List<string>();
bool notificationsOn = true;

SeedData();

bool running = true;
while (running)
{
    ShowMenu();
    string? choice = ReadLine();
    if (choice is null)
        break;

    Console.WriteLine();
    try
    {
        running = ExecuteCommand(choice.Trim());
    }
    catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is InvalidOperationException)
    {
        Console.WriteLine($"Помилка: {CleanMessage(ex.Message)}");
    }
    Console.WriteLine();
}

Console.WriteLine("Роботу завершено.");

void ShowMenu()
{
    Console.WriteLine("========== АЕРОПОРТ: ГОЛОВНЕ МЕНЮ ==========");
    Console.WriteLine(" 1. Табло рейсів");
    Console.WriteLine(" 2. Додати рейс");
    Console.WriteLine(" 3. Змінити статус рейсу");
    Console.WriteLine(" 4. Додати члена екіпажу до рейсу");
    Console.WriteLine(" 5. Забронювати квиток");
    Console.WriteLine(" 6. Скасувати бронювання");
    Console.WriteLine(" 7. Показати пасажирів та екіпаж");
    Console.WriteLine(" 8. Додати пасажира");
    Console.WriteLine(" 9. Термінали та виходи на посадку");
    Console.WriteLine("10. Додати термінал / вихід, змінити стан виходу");
    Console.WriteLine("11. Флот авіакомпанії");
    Console.WriteLine("12. Додати літак до флоту");
    Console.WriteLine("13. Клонувати літак");
    Console.WriteLine("14. Демонстрація поліморфізму");
    Console.WriteLine("15. Демонстрація делегатів");
    Console.WriteLine("16. Події: журнал і сповіщення");
    Console.WriteLine(" 0. Вихід");
    Console.Write("Ваш вибір: ");
}

bool ExecuteCommand(string command)
{
    switch (command)
    {
        case "1": ShowFlights(); break;
        case "2": AddFlight(); break;
        case "3": ChangeFlightStatus(); break;
        case "4": AddCrewMemberToFlight(); break;
        case "5": BookTicket(); break;
        case "6": CancelBooking(); break;
        case "7": ShowPeople(); break;
        case "8": AddPassenger(); break;
        case "9": ShowTerminals(); break;
        case "10": ManageTerminalsAndGates(); break;
        case "11": ShowFleet(); break;
        case "12": AddAircraft(); break;
        case "13": CloneAircraft(); break;
        case "14": DemonstratePolymorphism(); break;
        case "15": DemonstrateDelegates(); break;
        case "16": ManageEvents(); break;
        case "0": return false;
        default: Console.WriteLine("Невідомий пункт меню. Введіть число від 0 до 16."); break;
    }
    return true;
}

void ShowFlights()
{
    if (flights.Count == 0)
    {
        Console.WriteLine("Рейсів немає.");
        return;
    }

    Console.WriteLine("Табло рейсів (за часом відправлення):");
    List<Flight> sorted = new List<Flight>(flights);
    sorted.Sort();
    foreach (Flight flight in sorted)
    {
        flight.PrintToDisplay();
        Console.WriteLine($"   літак {flight.Aircraft.RegistrationNumber}, тривалість {flight.GetDuration():hh\\:mm}, " +
                          $"вільних місць {flight.GetAvailableSeats()}, екіпаж {flight.Crew.Count}, " +
                          $"капітан {(flight.HasCaptain() ? "є" : "немає")}, базова ціна {flight.BasePrice}");
    }
}

void AddFlight()
{
    string number = ReadText("Номер рейсу (наприклад, PS103)");
    Airport origin = PickAirport("Аеропорт відправлення (код IATA)");
    Airport destination = PickAirport("Аеропорт призначення (код IATA)");
    Aircraft aircraft = PickAircraft();
    DateTime departure = ReadDateTime($"Час відправлення ({DateTimeFormat})", DateTimeFormat);
    int minutes = ReadInt("Тривалість польоту, хвилин");

    Flight flight = new Flight(number, aircraft, origin, destination, departure, departure.AddMinutes(minutes));
    if (flights.Any(f => f.Number == flight.Number))
        throw new InvalidOperationException("Рейс з таким номером уже існує.");

    flights.Add(flight);
    if (notificationsOn)
        SubscribeToEvents(flight);
    origin.AddFlight(flight);
    destination.AddFlight(flight);
    Console.WriteLine("Рейс додано.");
    flight.PrintToDisplay();
}

void ChangeFlightStatus()
{
    Flight flight = PickFlight();
    Console.WriteLine($"Поточний статус: {flight.Status}");
    FlightStatus status = ReadEnum<FlightStatus>("Новий статус");
    flight.ChangeStatus(status);
    Console.WriteLine("Статус змінено.");
    flight.PrintToDisplay();
}

void AddCrewMemberToFlight()
{
    Flight flight = PickFlight();
    string firstName = ReadText("Ім'я");
    string lastName = ReadText("Прізвище");
    DateTime birthDate = ReadDateTime($"Дата народження ({DateFormat})", DateFormat);
    CrewRole role = ReadEnum<CrewRole>("Посада");
    string license = ReadText("Номер ліцензії (наприклад, KH1234)");

    CrewMember member = new CrewMember(firstName, lastName, birthDate, role, license);
    flight.AddCrewMember(member);
    crewMembers.Add(member);
    Console.WriteLine($"Додано до рейсу {flight.Number}: {member.GetFullName()} ({member.Role}).");
    Console.WriteLine($"Екіпаж рейсу: {flight.Crew.Count}, капітан {(flight.HasCaptain() ? "є" : "немає")}.");
}

void BookTicket()
{
    Flight flight = PickFlight();
    Passenger passenger = PickPassenger();
    SeatClass seatClass = ReadEnum<SeatClass>("Клас обслуговування");

    IBookable bookable = flight;
    Ticket ticket = bookable.Book(passenger, seatClass);
    Console.WriteLine("Квиток оформлено:");
    ticket.PrintToDisplay();
    Console.WriteLine($"Вільних місць на рейсі: {bookable.GetAvailableSeats()}");
}

void CancelBooking()
{
    Flight flight = PickFlight();
    string ticketNumber = ReadText("Номер квитка (наприклад, PS101-001)");

    IBookable bookable = flight;
    if (bookable.CancelBooking(ticketNumber))
        Console.WriteLine($"Бронювання скасовано. Вільних місць: {bookable.GetAvailableSeats()}");
    else
        Console.WriteLine("Квиток з таким номером не знайдено.");
}

void ShowPeople()
{
    List<Person> people = new List<Person>();
    people.AddRange(passengers);
    people.AddRange(crewMembers);
    if (people.Count == 0)
    {
        Console.WriteLine("Список порожній.");
        return;
    }

    foreach (Person person in people)
        person.PrintToDisplay();
}

void AddPassenger()
{
    string firstName = ReadText("Ім'я");
    string lastName = ReadText("Прізвище");
    DateTime birthDate = ReadDateTime($"Дата народження ({DateFormat})", DateFormat);
    string passport = ReadText("Номер паспорта (наприклад, AB123456)");

    Passenger passenger = new Passenger(firstName, lastName, birthDate, passport);
    if (passengers.Any(p => p.PassportNumber == passenger.PassportNumber))
        throw new InvalidOperationException("Пасажир з таким номером паспорта уже існує.");

    passengers.Add(passenger);
    Console.WriteLine("Пасажира додано.");
    passenger.PrintToDisplay();
}

void ShowTerminals()
{
    foreach (Airport airport in airports)
    {
        Console.WriteLine($"{airport.Name} ({airport.IataCode}), {airport.City}: " +
                          $"терміналів {airport.Terminals.Count}, виходів {airport.GetTotalGateCount()}");
        foreach (Terminal terminal in airport.Terminals)
        {
            Console.WriteLine($"  {terminal.Name}: виходів {terminal.GetGateCount()}, вільних {terminal.GetFreeGates().Count}");
            foreach (Gate gate in terminal.Gates)
                Console.WriteLine($"    вихід {gate.Number} - {(gate.IsOccupied ? "зайнятий" : "вільний")}");
        }
    }
}

void ManageTerminalsAndGates()
{
    Airport airport = PickAirport("Аеропорт (код IATA)");
    Console.WriteLine("1 - додати термінал, 2 - додати вихід на посадку, 3 - зайняти/звільнити вихід");
    string action = ReadText("Дія");

    switch (action)
    {
        case "1":
            Terminal terminal = airport.AddTerminal(ReadText("Назва терміналу"));
            Console.WriteLine($"Термінал \"{terminal.Name}\" додано.");
            break;
        case "2":
            Terminal target = PickTerminal(airport);
            Gate gate = target.AddGate(ReadText("Номер виходу"));
            Console.WriteLine($"Вихід {gate.Number} додано до терміналу \"{target.Name}\".");
            break;
        case "3":
            Terminal owner = PickTerminal(airport);
            string gateNumber = ReadText("Номер виходу");
            Gate? found = owner.Gates.FirstOrDefault(g => g.Number == gateNumber);
            if (found is null)
                throw new InvalidOperationException("Вихід не знайдено.");
            if (found.IsOccupied)
            {
                found.Release();
                Console.WriteLine($"Вихід {found.Number} звільнено.");
            }
            else
            {
                found.Occupy();
                Console.WriteLine($"Вихід {found.Number} зайнято.");
            }
            break;
        default:
            Console.WriteLine("Невідома дія.");
            break;
    }
}

void ShowFleet()
{
    Console.WriteLine($"Авіакомпанія {airline.Name} ({airline.Code})");
    List<Aircraft> sorted = new List<Aircraft>();
    foreach (Aircraft aircraft in airline)
        sorted.Add(aircraft);
    sorted.Sort();

    foreach (Aircraft aircraft in sorted)
        Console.WriteLine($"  {aircraft.RegistrationNumber}  {aircraft.Model}, місць: {aircraft.Capacity}");
    Console.WriteLine($"Усього літаків: {sorted.Count}, сумарна місткість: {airline.GetTotalCapacity()}");
}

void AddAircraft()
{
    string model = ReadText("Модель");
    string registration = ReadText("Бортовий номер (наприклад, UR-PSD)");
    int capacity = ReadInt("Кількість місць (10-850)");

    airline.AddAircraft(new Aircraft(model, registration, capacity));
    Console.WriteLine("Літак додано до флоту.");
}

void CloneAircraft()
{
    Aircraft original = PickAircraft();
    ICloneable cloneable = original;
    Aircraft copy = (Aircraft)cloneable.Clone();
    copy.RegistrationNumber = ReadText("Бортовий номер копії");

    airline.AddAircraft(copy);
    Console.WriteLine($"Створено копію: {copy.RegistrationNumber}, {copy.Model}, місць: {copy.Capacity}.");
    Console.WriteLine($"Оригінал і копія - різні об'єкти: {!ReferenceEquals(original, copy)}.");
}

void DemonstratePolymorphism()
{
    Console.WriteLine("1) Змінна базового типу Person, віртуальний метод PrintToDisplay():");
    List<Person> people = new List<Person>();
    people.AddRange(passengers);
    people.AddRange(crewMembers);
    foreach (Person person in people)
    {
        Console.WriteLine($"[{person.GetType().Name}]");
        person.PrintToDisplay();
    }

    Console.WriteLine();
    Console.WriteLine("2) Змінна типу інтерфейсу IPrintable:");
    List<IPrintable> printables = new List<IPrintable>();
    printables.AddRange(flights);
    foreach (Flight flight in flights)
        printables.AddRange(flight.Tickets);
    printables.AddRange(people);
    foreach (IPrintable item in printables)
    {
        Console.WriteLine($"[{item.GetType().Name}]");
        item.PrintToDisplay();
    }
}

string ReadText(string prompt)
{
    Console.Write($"{prompt}: ");
    return (ReadLine() ?? string.Empty).Trim();
}

string? ReadLine()
{
    string? line = Console.ReadLine();
    if (line is not null && Console.IsInputRedirected)
        Console.WriteLine(line);
    return line;
}

string CleanMessage(string message)
{
    string firstLine = message.Split('\n')[0];
    return Regex.Replace(firstLine, @"\s*\(Parameter '[^']*'\)", string.Empty).Trim();
}

int ReadInt(string prompt)
{
    if (!int.TryParse(ReadText(prompt), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        throw new FormatException("Потрібно ввести ціле число.");
    return value;
}

DateTime ReadDateTime(string prompt, string format)
{
    if (!DateTime.TryParseExact(ReadText(prompt), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime value))
        throw new FormatException($"Неправильний формат дати. Очікується: {format}.");
    return value;
}

T ReadEnum<T>(string title) where T : struct, Enum
{
    foreach (T item in Enum.GetValues<T>())
        Console.WriteLine($"  {Convert.ToInt32(item)} - {item}");
    int number = ReadInt(title);
    T value = (T)Enum.ToObject(typeof(T), number);
    if (!Enum.IsDefined(value))
        throw new ArgumentOutOfRangeException(title, "Невірний вибір зі списку.");
    return value;
}

Flight PickFlight()
{
    Console.WriteLine($"Доступні рейси: {string.Join(", ", flights.Select(f => f.Number))}");
    string number = ReadText("Номер рейсу");
    return flights.Find(f => f.Number == number) ?? throw new InvalidOperationException("Рейс не знайдено.");
}

Airport PickAirport(string prompt)
{
    Console.WriteLine($"Аеропорти: {string.Join(", ", airports.Select(a => a.IataCode))}");
    string code = ReadText(prompt);
    return airports.Find(a => a.IataCode == code) ?? throw new InvalidOperationException("Аеропорт не знайдено.");
}

Aircraft PickAircraft()
{
    Console.WriteLine($"Літаки: {string.Join(", ", airline.Select(a => a.RegistrationNumber))}");
    string registration = ReadText("Бортовий номер літака");
    return airline.FindAircraft(registration) ?? throw new InvalidOperationException("Літак не знайдено.");
}

Passenger PickPassenger()
{
    Console.WriteLine($"Пасажири: {string.Join(", ", passengers.Select(p => $"{p.PassportNumber} ({p.GetFullName()})"))}");
    string passport = ReadText("Номер паспорта");
    return passengers.Find(p => p.PassportNumber == passport) ?? throw new InvalidOperationException("Пасажира не знайдено.");
}

Terminal PickTerminal(Airport airport)
{
    Console.WriteLine($"Термінали: {string.Join(", ", airport.Terminals.Select(t => t.Name))}");
    string name = ReadText("Назва терміналу");
    return airport.Terminals.FirstOrDefault(t => t.Name == name) ?? throw new InvalidOperationException("Термінал не знайдено.");
}

void SeedData()
{
    Airport kharkiv = new Airport("Міжнародний аеропорт Харків", "HRK", "Харків");
    Airport kyiv = new Airport("Міжнародний аеропорт Бориспіль", "KBP", "Київ");
    Airport lviv = new Airport("Міжнародний аеропорт Львів", "LWO", "Львів");
    airports.AddRange(new[] { kharkiv, kyiv, lviv });

    Terminal t1 = kharkiv.AddTerminal("Термінал 1");
    t1.AddGate("A1");
    t1.AddGate("A2");
    Terminal d = kyiv.AddTerminal("Термінал D");
    d.AddGate("D1");
    d.AddGate("D2");
    d.AddGate("D3");
    lviv.AddTerminal("Термінал 1").AddGate("L1");

    airline.AddAircraft(new Aircraft("Boeing 737-800", "UR-PSA", 180));
    airline.AddAircraft(new Aircraft("Embraer 190", "UR-PSB", 100));
    airline.AddAircraft(new Aircraft("Airbus A320", "UR-PSC", 170));

    DateTime day = new DateTime(2027, 1, 15);
    Flight ps101 = new Flight("PS101", airline.FindAircraft("UR-PSA")!, kharkiv, kyiv, day.AddHours(10), day.AddHours(11.5));
    Flight ps102 = new Flight("PS102", airline.FindAircraft("UR-PSB")!, kyiv, lviv, day.AddHours(8.5), day.AddHours(9.5));
    foreach (Flight flight in new[] { ps101, ps102 })
    {
        flights.Add(flight);
        SubscribeToEvents(flight);
        flight.Origin.AddFlight(flight);
        flight.Destination.AddFlight(flight);
    }

    CrewMember captain = new CrewMember("Олег", "Коваленко", new DateTime(1985, 3, 10), CrewRole.Captain, "KH1234");
    ps101.AddCrewMember(captain);
    crewMembers.Add(captain);

    passengers.Add(new Passenger("Іван", "Петренко", new DateTime(1995, 5, 20), "AB123456"));
    passengers.Add(new Passenger("Марія", "Мельник", new DateTime(2001, 9, 12), "CD654321"));
}

void SubscribeToEvents(Flight flight)
{
    flight.StatusChanged += OnStatusChanged;
    flight.StatusChanged += WriteStatusToJournal;
    flight.TicketBooked += OnTicketBooked;
    flight.TicketCancelled += OnTicketCancelled;
}

void UnsubscribeFromEvents(Flight flight)
{
    flight.StatusChanged -= OnStatusChanged;
    flight.StatusChanged -= WriteStatusToJournal;
    flight.TicketBooked -= OnTicketBooked;
    flight.TicketCancelled -= OnTicketCancelled;
}

void OnStatusChanged(Flight flight, FlightStatus oldStatus, FlightStatus newStatus)
{
    Console.WriteLine($"[Подія] Рейс {flight.Number}: статус змінено {oldStatus} -> {newStatus}");
}

void WriteStatusToJournal(Flight flight, FlightStatus oldStatus, FlightStatus newStatus)
{
    journal.Add($"Рейс {flight.Number}: статус {oldStatus} -> {newStatus}");
}

void OnTicketBooked(object? sender, TicketEventArgs e)
{
    Ticket ticket = e.Ticket;
    string text = $"Квиток {ticket.Number} заброньовано: {ticket.Passenger.GetFullName()}, {ticket.SeatClass}, {ticket.Price:0.##}";
    Console.WriteLine($"[Подія] {text}");
    journal.Add(text);
}

void OnTicketCancelled(object? sender, TicketEventArgs e)
{
    Ticket ticket = e.Ticket;
    string text = $"Квиток {ticket.Number} скасовано: {ticket.Passenger.GetFullName()}";
    Console.WriteLine($"[Подія] {text}");
    journal.Add(text);
}

void ManageEvents()
{
    Console.WriteLine($"Сповіщення: {(notificationsOn ? "увімкнено" : "вимкнено")}. Записів у журналі: {journal.Count}.");
    Console.WriteLine("1 - показати журнал подій");
    Console.WriteLine("2 - перемкнути сповіщення (підписка += / відписка -=)");
    Console.WriteLine("3 - очистити журнал");
    switch (ReadText("Дія"))
    {
        case "1":
            if (journal.Count == 0)
                Console.WriteLine("Журнал порожній.");
            for (int i = 0; i < journal.Count; i++)
                Console.WriteLine($"{i + 1}. {journal[i]}");
            break;
        case "2":
            foreach (Flight flight in flights)
            {
                if (notificationsOn)
                    UnsubscribeFromEvents(flight);
                else
                    SubscribeToEvents(flight);
            }
            notificationsOn = !notificationsOn;
            Console.WriteLine($"Сповіщення {(notificationsOn ? "увімкнено" : "вимкнено")}.");
            break;
        case "3":
            journal.Clear();
            Console.WriteLine("Журнал очищено.");
            break;
        default:
            Console.WriteLine("Невірний вибір.");
            break;
    }
}

void DemonstrateDelegates()
{
    Airport airport = PickAirport("Аеропорт для демонстрації (код IATA)");
    Flight flight = PickFlight();

    Console.WriteLine();
    Console.WriteLine("1) Predicate<Flight>: рейси аеропорту, що вилітають до 12:00");
    Predicate<Flight> beforeNoon = x => x.DepartureTime.Hour < 12;
    List<Flight> morningFlights = airport.FindFlights(beforeNoon);
    if (morningFlights.Count == 0)
        Console.WriteLine("  (таких рейсів немає)");
    foreach (Flight item in morningFlights)
        item.PrintToDisplay();

    Console.WriteLine("2) Func<Flight, TKey>: рейси аеропорту, відсортовані за тривалістю");
    foreach (Flight item in airport.SortFlights(x => x.GetDuration()))
        Console.WriteLine($"  {item.Number}: {item.GetDuration().TotalMinutes:0} хв");

    Console.WriteLine($"3) Action<Ticket> (багатоадресний): квитки рейсу {flight.Number}");
    int ticketCount = 0;
    decimal revenue = 0;
    Action<Ticket> collect = t => { ticketCount++; revenue += t.Price; };
    collect += t => Console.WriteLine($"  {t.Number}: {t.Passenger.GetFullName()}, {t.SeatClass}, {t.Price:0.##}");
    flight.ForEachTicket(collect);
    Console.WriteLine($"  Квитків: {ticketCount}, виручка: {revenue:0.##}");

    Console.WriteLine("4) Action<Aircraft> і Predicate<Aircraft>: флот авіакомпанії");
    airline.ForEachAircraft(a => Console.WriteLine($"  {a.RegistrationNumber}: {a.Model}, {a.Capacity} місць"));
    Console.WriteLine($"  Літаків із місткістю від 150 місць: {airline.GetAircraftWhere(a => a.Capacity >= 150).Count}");

    Console.WriteLine($"5) Власний делегат PriceCalculator для рейсу {flight.Number}");
    PrintPrices("звичайні ціни");
    flight.PriceCalculator = (price, seatClass) => Flight.DefaultPriceCalculator(price, seatClass) * 0.8m;
    PrintPrices("акція -20%");
    flight.PriceCalculator = Flight.DefaultPriceCalculator;
    PrintPrices("відновлено");

    Console.WriteLine("6) Багатоадресний делегат Action<string>");
    Action<string> notify = text => Console.WriteLine("  [екран] " + text);
    notify += journal.Add;
    notify("Демонстрацію делегатів виконано");
    Console.WriteLine($"  Записів у журналі подій: {journal.Count}");

    void PrintPrices(string title)
    {
        string prices = string.Join(", ", Enum.GetValues<SeatClass>().Select(c => $"{c} = {flight.PriceCalculator(flight.BasePrice, c):0.##}"));
        Console.WriteLine($"  {title}: {prices}");
    }
}
