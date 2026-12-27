using System;

namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalGames = 0;
            int totalWins = 0;
            int totalAttemptsAllGames = 0;
            int bestScore = int.MaxValue;

            Random random = new Random();
            string playAgain = "y";

            while (playAgain == "y")
            {
                Console.WriteLine("\n=== Number Guessing Game ===");
                Console.WriteLine("Select difficulty level:");
                Console.WriteLine("1. Easy (1-50, 10 attempts)");
                Console.WriteLine("2. Medium (1-100, 7 attempts)");
                Console.WriteLine("3. Hard (1-500, 10 attempts)");
                Console.Write("Your choice (1-3): ");

                string choice = Console.ReadLine() ?? "";
                int maxNumber = 100;
                int maxAttempts = 7;

                if (choice == "1")
                {
                    maxNumber = 50;
                    maxAttempts = 10;
                }
                else if (choice == "3")
                {
                    maxNumber = 500;
                    maxAttempts = 10;
                }
                else
                {
                    maxNumber = 100;
                    maxAttempts = 7;
                }

                int secretNumber = random.Next(1, maxNumber + 1);
                int attempts = 0;
                int wrongAttempts = 0;
                bool hintUsed = false;
                bool won = false;

                totalGames++;
                Console.WriteLine($"\nI picked a number between 1 and {maxNumber}. You have {maxAttempts} attempts!");

                while (attempts < maxAttempts)
                {
                    Console.Write($"\nAttempt {attempts + 1}/{maxAttempts} - Your guess: ");
                    string input = Console.ReadLine() ?? "";

                    if (!int.TryParse(input, out int guess))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Please enter a valid number!");
                        Console.ResetColor();
                        continue;
                    }

                    if (guess < 1 || guess > maxNumber)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Please enter a number between 1 and {maxNumber}!");
                        Console.ResetColor();
                        continue;
                    }

                    attempts++;

                    if (guess == secretNumber)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Correct! You guessed {secretNumber} in {attempts} attempts.");
                        Console.ResetColor();
                        totalWins++;
                        totalAttemptsAllGames += attempts;
                        if (attempts < bestScore)
                        {
                            bestScore = attempts;
                        }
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
                        Console.Write("You've missed 3 times! Want a range hint? (y/n): ");
                        string hintChoice = (Console.ReadLine() ?? "").Trim().ToLower();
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

                if (!won)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nGame Over! You ran out of attempts. The number was {secretNumber}.");
                    Console.ResetColor();
                }

                Console.Write("\nPlay again? (y/n): ");
                playAgain = (Console.ReadLine() ?? "").Trim().ToLower();
            }

            Console.WriteLine("\n=== Game Statistics ===");
            Console.WriteLine($"Games played: {totalGames}");
            Console.WriteLine($"Games won: {totalWins}");
            if (totalWins > 0)
            {
                double averageAttempts = (double)totalAttemptsAllGames / totalWins;
                Console.WriteLine($"Best score: {bestScore} attempts");
                Console.WriteLine($"Average attempts: {averageAttempts:F1}");
            }
        }
    }
}
