using System; // Allows use of basic system functions like Console

class Program
{
    static void Main(string[] args)
    {
        int evenSum = 0; // Variable to store sum of even numbers
        int oddSum = 0;  // Variable to store sum of odd numbers

        // Loop from 0 to 9
        for (int i = 0; i <= 9; i++)
        {
            // Check if the number is even
            if (i % 2 == 0)
            {
                Console.WriteLine(i + " is an even number"); // Print even number
                evenSum += i; // Add even number to evenSum
            }
            else
            {
                Console.WriteLine(i + " is an odd number"); // Print odd number
                oddSum += i; // Add odd number to oddSum
            }
        }

        // Display total sum of even numbers
        Console.WriteLine("\nTotal of even numbers : " + evenSum);

        // Display total sum of odd numbers
        Console.WriteLine("Total of odd numbers : " + oddSum);

        Console.ReadLine(); // Wait for user input before closing the program
    }
}