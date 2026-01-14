 using System;

namespace Week2Practices
    {
        class Program
        {
            static void Main(string[] args)
            {
                bool keepRunning = true;

                while (keepRunning)
                {
                    Console.Clear();
                    Console.WriteLine("Week 2 Practices - Main Menu");
                    Console.WriteLine("-----------------------------");
                    Console.WriteLine("Choose a program to run:");
                    Console.WriteLine("1. Bank Account Practice");
                    Console.WriteLine("2. Find Smallest Missing Positive");
                    Console.WriteLine("0. Exit");
                    Console.Write("\nEnter choice: ");

                    string choice = Console.ReadLine();

                    Console.WriteLine(); // Add some spacing

                    switch (choice)
                    {
                        case "1":
                            // Calls the existing bank logic (moved to step 2)
                            BankPractices.Run();
                            break;
                        case "2":
                            // Calls the new logic from Step 1
                            SmallestMissingPositive.Run();
                            break;
                        case "0":
                            keepRunning = false;
                            continue; // Skip the "Press Enter" prompt on exit
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }

                    if (keepRunning)
                    {
                        Console.WriteLine("\nPress Enter to return to menu...");
                        Console.ReadLine();
                    }
                }
            }
        }
    }


