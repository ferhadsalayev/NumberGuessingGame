using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NumberGuessingGame
{
    class PlayerStats
    {
        public string Name { get; set; } = "";
        public int Points { get; set; }
        public int GamesPlayed { get; set; }
        public int GamesWon { get; set; }
    }

    internal class Program
    {
        static string LeaderboardFile = "leaderboard.txt";

        static void Main(string[] args)
        {
            List<PlayerStats> leaderboard = LoadLeaderboard();
            Random random = new Random();

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n=== NUMBER GUESSING GAME ===");
                Console.ResetColor();
                Console.WriteLine("1. Play Game");
                Console.WriteLine("2. Leaderboard");
                Console.WriteLine("3. Exit");
                Console.Write("Select an option (1-3): ");

                string menuChoice = (Console.ReadLine() ?? "").Trim();

                if (menuChoice == "1")
                {
                    PlayGame(leaderboard, random);
                    SaveLeaderboard(leaderboard);
                }
                else if (menuChoice == "2")
                {
                    ShowLeaderboard(leaderboard);
                }
                else if (menuChoice == "3")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid option! Please enter 1, 2, or 3.");
                    Console.ResetColor();
                }
            }
        }

        static bool IsMenuCommand(string value)
        {
            return value == "m" || value == "menu" || value == "0" || value == "q" || value == "exit";
        }

        static void PlayGame(List<PlayerStats> leaderboard, Random random)
        {
            string playerName = "";
            while (true)
            {
                Console.Write("\nEnter your name (letters only, or 'menu' to return): ");
                playerName = (Console.ReadLine() ?? "").Trim();

                if (IsMenuCommand(playerName.ToLower()))
                {
                    Console.WriteLine("Returning to main menu...");
                    return;
                }

                if (!string.IsNullOrEmpty(playerName) && playerName.All(c => char.IsLetter(c) || c == ' '))
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a valid name using only letters (no numbers or symbols)!");
                Console.ResetColor();
            }

            PlayerStats? player = leaderboard.FirstOrDefault(p => p.Name.Equals(playerName, StringComparison.OrdinalIgnoreCase));
            if (player == null)
            {
                player = new PlayerStats { Name = playerName };
                leaderboard.Add(player);
            }

            int maxNumber = 100;
            int maxAttempts = 7;
            int difficultyMultiplier = 20;

            while (true)
            {
                Console.WriteLine($"\nWelcome, {player.Name}! (Current Points: {player.Points}, Games Played: {player.GamesPlayed})");
                Console.WriteLine("Select difficulty level:");
                Console.WriteLine("1. Easy (1-50, 10 attempts)");
                Console.WriteLine("2. Medium (1-100, 7 attempts)");
                Console.WriteLine("3. Hard (1-500, 10 attempts)");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Your choice (0-3): ");

                string choice = (Console.ReadLine() ?? "").Trim().ToLower();
                if (IsMenuCommand(choice))
                {
                    Console.WriteLine("Returning to main menu...");
                    return;
                }

                if (choice == "1")
                {
                    maxNumber = 50;
                    maxAttempts = 10;
                    difficultyMultiplier = 10;
                    break;
                }
                if (choice == "2")
                {
                    maxNumber = 100;
                    maxAttempts = 7;
                    difficultyMultiplier = 20;
                    break;
                }
                if (choice == "3")
                {
                    maxNumber = 500;
                    maxAttempts = 10;
                    difficultyMultiplier = 30;
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid choice! Enter 1, 2, 3, or 0 to return to menu.");
                Console.ResetColor();
            }

            int secretNumber = random.Next(1, maxNumber + 1);
            int attempts = 0;
            int wrongAttempts = 0;
            bool hintUsed = false;
            bool won = false;
            bool exitedToMenu = false;

            Console.WriteLine($"\nI picked a number between 1 and {maxNumber}. You have {maxAttempts} attempts!");
            Console.WriteLine("Tip: Type 'm', 'menu', or '0' anytime to return to the main menu.");

            while (attempts < maxAttempts)
            {
                Console.Write($"\nAttempt {attempts + 1}/{maxAttempts} - Your guess (m = menu): ");
                string input = (Console.ReadLine() ?? "").Trim().ToLower();

                if (IsMenuCommand(input))
                {
                    exitedToMenu = true;
                    Console.WriteLine("Game cancelled. Returning to main menu...");
                    break;
                }

                if (!int.TryParse(input, out int guess))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please enter a valid number (or 'm' to return to menu)!");
                    Console.ResetColor();
                    continue;
                }

                if (guess < 1 || guess > maxNumber)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Please enter a number between 1 and {maxNumber}! (Type 'm' to return to menu)");
                    Console.ResetColor();
                    continue;
                }

                attempts++;

                if (guess == secretNumber)
                {
                    int remainingAttempts = maxAttempts - attempts;
                    int earnedPoints = (remainingAttempts + 1) * difficultyMultiplier;
                    if (hintUsed)
                    {
                        earnedPoints = Math.Max(10, earnedPoints / 2);
                    }

                    player.GamesPlayed++;
                    player.Points += earnedPoints;
                    player.GamesWon++;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Correct! You guessed {secretNumber} in {attempts} attempts.");
                    Console.WriteLine($"You earned +{earnedPoints} points! Total Points: {player.Points}");
                    Console.ResetColor();
                    won = true;
                    break;
                }

                wrongAttempts++;

                Console.ForegroundColor = ConsoleColor.Yellow;
                if (guess < secretNumber)
                {
                    Console.WriteLine("Hint: Too low! Try a higher number.");
                }
                else
                {
                    Console.WriteLine("Hint: Too high! Try a lower number.");
                }
                Console.ResetColor();

                if (wrongAttempts == 3 && !hintUsed && attempts < maxAttempts)
                {
                    Console.Write("You've missed 3 times! Want a range hint? (Points will be halved) (y/n/m): ");
                    string hintChoice = (Console.ReadLine() ?? "").Trim().ToLower();
                    if (IsMenuCommand(hintChoice))
                    {
                        exitedToMenu = true;
                        Console.WriteLine("Game cancelled. Returning to main menu...");
                        break;
                    }
                    if (hintChoice == "y")
                    {
                        int rangeMin = Math.Max(1, secretNumber - random.Next(3, 8));
                        int rangeMax = Math.Min(maxNumber, secretNumber + random.Next(3, 8));
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"Special Hint: The number is between {rangeMin} and {rangeMax}!");
                        Console.ResetColor();
                        hintUsed = true;
                    }
                }
            }

            if (!exitedToMenu && !won)
            {
                player.GamesPlayed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nGame Over! You ran out of attempts. The number was {secretNumber}.");
                Console.ResetColor();
            }
        }

        static void ShowLeaderboard(List<PlayerStats> leaderboard)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== LEADERBOARD ===");
            Console.ResetColor();

            if (leaderboard.Count == 0)
            {
                Console.WriteLine("No players yet. Play a game first!");
                return;
            }

            var sorted = leaderboard.OrderByDescending(p => p.Points).ThenByDescending(p => p.GamesWon).ToList();
            Console.WriteLine($"{"#",-4}{"Name",-18}{"Points",-10}{"Played",-10}{"Wins",-6}");
            Console.WriteLine(new string('-', 48));

            for (int i = 0; i < sorted.Count; i++)
            {
                var p = sorted[i];
                Console.WriteLine($"{i + 1,-4}{p.Name,-18}{p.Points,-10}{p.GamesPlayed,-10}{p.GamesWon,-6}");
            }
        }

        static List<PlayerStats> LoadLeaderboard()
        {
            var list = new List<PlayerStats>();
            if (!File.Exists(LeaderboardFile))
            {
                return list;
            }

            foreach (string line in File.ReadAllLines(LeaderboardFile))
            {
                string[] parts = line.Split('|');
                if (parts.Length == 4 &&
                    int.TryParse(parts[1], out int points) &&
                    int.TryParse(parts[2], out int played) &&
                    int.TryParse(parts[3], out int won))
                {
                    list.Add(new PlayerStats
                    {
                        Name = parts[0],
                        Points = points,
                        GamesPlayed = played,
                        GamesWon = won
                    });
                }
            }
            return list;
        }

        static void SaveLeaderboard(List<PlayerStats> leaderboard)
        {
            var lines = leaderboard.Select(p => $"{p.Name}|{p.Points}|{p.GamesPlayed}|{p.GamesWon}");
            File.WriteAllLines(LeaderboardFile, lines);
        }
    }
}
