using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using LINQPad;   // обов'язково для Dump()

namespace Practice_Linq
{
    public class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\korsa\Desktop\1\Practice_Linq_Task-master\data\results_2010.json";

            List<FootballGame> games = ReadFromFileJson(path);

            int test_count = games.Count();
            $"Test value = {test_count}.".Dump();    // 13049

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

        // Десеріалізація json-файлу у колекцію List<FootballGame>
        static List<FootballGame> ReadFromFileJson(string path)
        {
            var json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<FootballGame>>(json, options);
        }


        // Запит 1
        static void Query1(List<FootballGame> games)
        {
            //Query 1: Вивести всі матчі, які відбулися в Україні у 2012 році.

            var selectedGames = games
                .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012)
                .OrderBy(g => g.Date)
                .Select(g => new {
                    Date = g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score = $"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 1 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 2
        static void Query2(List<FootballGame> games)
        {
            //Query 2: Вивести Friendly матчі збірної Італії, які вона провела з 2020 року.  

            var selectedGames = games
                .Where(g => g.Tournament == "Friendly" && g.Date.Year >= 2020 &&
                           (g.Home_team == "Italy" || g.Away_team == "Italy"))
                .OrderBy(g => g.Date)
                .Select(g => new {
                    Date = g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score = $"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 2 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 3
        static void Query3(List<FootballGame> games)
        {
            //Query 3: Вивести всі домашні матчі збірної Франції за 2021 рік, де вона зіграла у нічию.

            var selectedGames = games
                .Where(g => g.Date.Year == 2021 &&
                            g.Home_team == "France" &&
                            g.Country == "France" &&
                            g.Home_score == g.Away_score)
                .OrderBy(g => g.Date)
                .Select(g => new {
                    Date = g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score = $"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 3 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 4
        static void Query4(List<FootballGame> games)
        {
            //Query 4: Вивести всі матчі збірної Германії з 2018 року по 2020 рік (включно), в яких вона на виїзді програла.

            var selectedGames = games
                .Where(g => g.Away_team == "Germany" &&
                            g.Date.Year >= 2018 && g.Date.Year <= 2020 &&
                            g.Away_score < g.Home_score)
                .OrderBy(g => g.Date)
                .Select(g => new {
                    Date = g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score = $"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 4 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 5
        static void Query5(List<FootballGame> games)
        {
            //Query 5: Вивести всі кваліфікаційні матчі ... перемога України у Києві/Харкові

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro qualification" &&
                           (g.City == "Kyiv" || g.City == "Kharkiv") &&
                           ((g.Home_team == "Ukraine" && g.Home_score > g.Away_score) ||
                            (g.Away_team == "Ukraine" && g.Away_score > g.Home_score)))
                .OrderBy(g => g.Date)
                .Select(g => new {
                    Date = g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score = $"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 5 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 6
        static void Query6(List<FootballGame> games)
        {
            //Query 6: матчі FIFA World Cup 2022 (8 останніх)

            var selectedGames = games
                .Where(g => g.Tournament == "FIFA World Cup" && g.Date.Year == 2022)
                .OrderByDescending(g => g.Date)
                .Take(8)
                .Select(g => new {
                    Date = g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score = $"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 6 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 7
        static void Query7(List<FootballGame> games)
        {
            //Query 7: перший виграш України у 2023

            var g = games
                .Where(x => x.Date.Year == 2023 &&
                           ((x.Home_team == "Ukraine" && x.Home_score > x.Away_score) ||
                            (x.Away_team == "Ukraine" && x.Away_score > x.Home_score)))
                .OrderBy(x => x.Date)
                .FirstOrDefault();

            "\n======================== QUERY 7 ========================".Dump();

            if (g != null)
                new[] { new { Date=g.Date.ToString("dd.MM.yyyy"), g.Home_team, g.Away_team, Score=$"{g.Home_score}-{g.Away_score}", g.Country } }.Dump();
            else "null".Dump();
        }


        // Запит 8
        static void Query8(List<FootballGame> games)
        {
            //Query 8: Євро-2012 матчі в Україні (MatchYear/Teams/Goals)

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro" && g.Date.Year == 2012 && g.Country=="Ukraine")
                .Select(g => new {
                    MatchYear=g.Date.Year,
                    Team1=g.Home_team,
                    Team2=g.Away_team,
                    Goals=g.Home_score+g.Away_score
                });

            "\n======================== QUERY 8 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 9
        static void Query9(List<FootballGame> games)
        {
            //Query 9: Nations League → Win/Loss/Draw

            var selectedGames = games
                .Where(g=>g.Tournament=="UEFA Nations League" && g.Date.Year==2023)
                .Select(g => new {
                    MatchYear=g.Date.Year,
                    Game=$"{g.Home_team}-{g.Away_team}",
                    Result=g.Home_score>g.Away_score?"Win":g.Home_score<g.Away_score?"Loss":"Draw"
                });

            "\n======================== QUERY 9 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 10
        static void Query10(List<FootballGame> games)
        {
            //Query 10: Gold Cup July 2023 (5-10 матчі)

            var selectedGames = games
                .Where(g=>g.Tournament=="Gold Cup" && g.Date.Year==2023 && g.Date.Month==7)
                .OrderBy(g=>g.Date).ThenBy(g=>g.Home_team)
                .Skip(4).Take(6)
                .Select(g=>new{
                    Date=g.Date.ToString("dd.MM.yyyy"),
                    g.Home_team,
                    g.Away_team,
                    Score=$"{g.Home_score}-{g.Away_score}",
                    g.Country
                });

            "\n======================== QUERY 10 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 11
        static void Query11(List<FootballGame> games)
        {
            //Query 11: 10 країн у 2020 без повторів

            var selectedGames = games
                .Where(g=>g.Date.Year==2020)
                .Select(g=>new{g.Country})
                .Distinct()
                .OrderBy(x=>x.Country)
                .Take(10);

            "\n======================== QUERY 11 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 12
        static void Query12(List<FootballGame> games)
        {
            //Query 12: Турніри >200 матчів після 2022

            var selectedGames = games
                .Where(g=>g.Date.Year>=2022)
                .GroupBy(g=>g.Tournament)
                .Select(x=>new{Tournament=x.Key,Count=x.Count()})
                .Where(x=>x.Count>200)
                .OrderByDescending(x=>x.Count);

            "\n======================== QUERY 12 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 13
        static void Query13(List<FootballGame> games)
        {
            //Query 13: ТОП-3 neutral country

            var selectedGames = games
                .Where(g=>g.Neutral)
                .GroupBy(g=>g.Country)
                .Select(g=>new{Country=g.Key,Count=g.Count()})
                .OrderByDescending(x=>x.Count)
                .Take(3);

            "\n======================== QUERY 13 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 14
        static void Query14(List<FootballGame> games)
        {
            //Query 14: ТОП-5 турнірів AvgGoals

            var selectedGames = games
                .GroupBy(g=>g.Tournament)
                .Select(g=>new{Tournament=g.Key,AvgGoals=g.Average(x=>x.Home_score+x.Away_score)})
                .OrderByDescending(x=>x.AvgGoals)
                .Take(5);

            "\n======================== QUERY 14 ========================".Dump();
            selectedGames.Dump();
        }


        // Запит 15 (**)
        static void Query15(List<FootballGame> games)
        {
            //Query 15: Команди з 1 матчем за весь час

            var selectedGames = games
                .Select(g=>g.Home_team).Concat(games.Select(g=>g.Away_team))
                .GroupBy(t=>t)
                .Select(x=>new{Team=x.Key,Count=x.Count()})
                .Where(x=>x.Count==1)
                .OrderBy(x=>x.Team);

            "\n======================== QUERY 15 ========================".Dump();
            selectedGames.Dump();
        }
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
}
