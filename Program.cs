using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Luck_Draw_Simulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int users = 20;
            int[] luckyNumbers = new int[users];
            int[] winningNumbers = { 2, 25, 5, 56, 56, 17 }; // Predefined winning numbers

            Console.WriteLine(" Lucky Number Entry ");

            for (int i = 0; i < users; i++)
            {
                int number;

                while (true)
                {
                    Console.Write($"User #{i + 1}, enter your lucky number (1-99): ");
                    bool isValid = int.TryParse(Console.ReadLine(), out number);

                    if (isValid && number >= 1 && number <= 99)
                        break;
                    else
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 99.");
                }

                luckyNumbers[i] = number;
            }

            Console.WriteLine("\nResults:");

            for (int i = 0; i < users; i++)
            {
                int number = luckyNumbers[i];
                bool isWinner = false;

                foreach (int win in winningNumbers)
                {
                    if (number == win)
                    {
                        isWinner = true;
                        break;
                    }
                }

                if (isWinner)
                    Console.WriteLine($"User #{i + 1}: {number} - 🎉 Congratulations! You picked a winning number!");
                else
                    Console.WriteLine($"User #{i + 1}: {number} - Sorry, not a winning number.");
            }
        }
    }
}
