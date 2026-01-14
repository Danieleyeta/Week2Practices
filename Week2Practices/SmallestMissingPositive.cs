using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2Practices
{
    public class SmallestMissingPositive
    {
        // This is the function logic you asked to complete
        public static int findSmallestMissingPositive(List<int> orderNumbers)
        {
            // Filter out non-positive numbers and store distinct positives in a HashSet for fast lookup
            HashSet<int> positives = new HashSet<int>(orderNumbers.Where(n => n > 0));

            // Start checking from 1 upwards
            int i = 1;
            while (true)
            {
                if (!positives.Contains(i))
                {
                    return i; // Found the missing number
                }
                i++;
            }
        }

        // This method handles the user input/output interactions
        public static void Run()
        {
            Console.WriteLine("--- Find Smallest Missing Positive ---");
            Console.WriteLine("Enter the count of numbers:");

            // Added error handling for safety
            if (!int.TryParse(Console.ReadLine(), out int orderNumbersCount))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return;
            }

            Console.WriteLine("Enter numbers one by one:");
            List<int> orderNumbers = new List<int>();

            for (int i = 0; i < orderNumbersCount; i++)
            {
                if (int.TryParse(Console.ReadLine(), out int orderNumbersItem))
                {
                    orderNumbers.Add(orderNumbersItem);
                }
            }

            int result = findSmallestMissingPositive(orderNumbers);

            Console.WriteLine($"The smallest missing positive integer is: {result}");
        }
    }
}
   