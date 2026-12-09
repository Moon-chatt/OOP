<Query Kind="Program" />

void Main()
{
    string path = Path.Combine(Path.GetDirectoryName(Util.CurrentQueryPath) ?? "", "data", "results_2010.json");

    List<FootballGame> games = ReadFromFileJson(path);

    int test_count = games.Count();
    test_count.Dump("Test value");

    Query1(games);
    Query2(games);
    Query3(games);
    Query4(games);
    Query5(games);
    Query6(games);
    Query7(games);
    Query8(games);
    Query9(games);
    Query10(games);
    Query11(games);
    Query12(games);
    Query13(games);
    Query14(games);
    Query15(games);
}

List<FootballGame> ReadFromFileJson(string path)
{
    string jsondata = File.ReadAllText(path);

    var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };

    List<FootballGame> games = System.Text.Json.JsonSerializer.Deserialize<List<FootballGame>>(jsondata, options);

    return games;
}

void Query1(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012);

    selectedGames.Dump("Query 1");
}

void Query2(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Tournament == "Friendly"
                 && (g.Home_team == "Italy" || g.Away_team == "Italy")
                 && g.Date.Year >= 2020);

    selectedGames.Dump("Query 2");
}

void Query3(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Home_team == "France"
                 && g.Country == "France"
                 && g.Date.Year == 2021
                 && g.Home_score == g.Away_score);

    selectedGames.Dump("Query 3");
}

void Query4(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Country != "Germany"
                 && g.Date.Year >= 2018
                 && g.Date.Year <= 2020
                 && ((g.Home_team == "Germany" && g.Home_score < g.Away_score)
                  || (g.Away_team == "Germany" && g.Away_score < g.Home_score)));

    selectedGames.Dump("Query 4");
}

void Query5(List<FootballGame> games)
{
    string[] cities = { "Kyiv", "Kiev", "Kharkiv", "Kharkov" };

    var selectedGames = games
        .Where(g => g.Tournament == "UEFA Euro qualification"
                 && cities.Contains(g.City)
                 && ((g.Home_team == "Ukraine" && g.Home_score > g.Away_score)
                  || (g.Away_team == "Ukraine" && g.Away_score > g.Home_score)));

    selectedGames.Dump("Query 5");
}

void Query6(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Tournament == "FIFA World Cup")
        .OrderBy(g => g.Date)
        .TakeLast(8)
        .Reverse();

    selectedGames.Dump("Query 6");
}

void Query7(List<FootballGame> games)
{
    FootballGame? g = games
        .Where(x => x.Date.Year == 2023)
        .OrderBy(x => x.Date)
        .FirstOrDefault(x => (x.Home_team == "Ukraine" && x.Home_score > x.Away_score)
                          || (x.Away_team == "Ukraine" && x.Away_score > x.Home_score));

    g.Dump("Query 7");
}

void Query8(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Tournament == "UEFA Euro" && g.Date.Year == 2012 && g.Country == "Ukraine")
        .Select(g => new
        {
            MatchYear = g.Date.Year,
            Team1 = g.Home_team,
            Team2 = g.Away_team,
            Goals = g.Home_score + g.Away_score
        });

    selectedGames.Dump("Query 8");
}

void Query9(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Tournament == "UEFA Nations League" && g.Date.Year == 2023)
        .Select(g => new
        {
            MatchYear = g.Date.Year,
            Game = $"{g.Home_team}-{g.Away_team}",
            Result = g.Home_score > g.Away_score ? "Win"
                   : g.Home_score < g.Away_score ? "Loss"
                   : "Draw"
        });

    selectedGames.Dump("Query 9");
}

void Query10(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Tournament == "Gold Cup" && g.Date.Year == 2023 && g.Date.Month == 7)
        .OrderBy(g => g.Date)
        .Skip(4)
        .Take(6);

    selectedGames.Dump("Query 10");
}

void Query11(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Date.Year == 2020)
        .Select(g => g.Country)
        .Distinct()
        .OrderBy(c => c)
        .Take(10);

    selectedGames.Dump("Query 11");
}

void Query12(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Date.Year >= 2022)
        .GroupBy(g => g.Tournament)
        .Select(grp => new
        {
            Tournament = grp.Key,
            Count = grp.Count()
        })
        .Where(t => t.Count > 200)
        .OrderByDescending(t => t.Count);

    selectedGames.Dump("Query 12");
}

void Query13(List<FootballGame> games)
{
    var selectedGames = games
        .Where(g => g.Neutral)
        .GroupBy(g => g.Country)
        .Select(grp => new
        {
            Country = grp.Key,
            Count = grp.Count()
        })
        .OrderByDescending(c => c.Count)
        .Take(3);

    selectedGames.Dump("Query 13");
}

void Query14(List<FootballGame> games)
{
    var selectedGames = games
        .GroupBy(g => g.Tournament)
        .Select(grp => new
        {
            Tournament = grp.Key,
            AvgGoals = grp.Average(g => g.Home_score + g.Away_score)
        })
        .OrderByDescending(t => t.AvgGoals)
        .Take(5);

    selectedGames.Dump("Query 14");
}

void Query15(List<FootballGame> games)
{
    var selectedGames = games
        .Select(g => g.Home_team)
        .Concat(games.Select(g => g.Away_team))
        .GroupBy(team => team)
        .Select(grp => new
        {
            Team = grp.Key,
            Count = grp.Count()
        })
        .Where(t => t.Count == 1)
        .OrderBy(t => t.Team);

    selectedGames.Dump("Query 15");
}

public class FootballGame
{
    public DateTime Date { get; set; }
    public string Home_team { get; set; }
    public string Away_team { get; set; }
    public int Home_score { get; set; }
    public int Away_score { get; set; }
    public string Tournament { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public bool Neutral { get; set; }
}
