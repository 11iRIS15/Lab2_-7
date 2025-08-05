using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the size of the square matrix (N >= 3): ");
        int n = int.Parse(Console.ReadLine());

        if (n < 3)
        {
            Console.WriteLine("Matrix size must be at least 3.");
            return;
        }

        int[,] matrix = new int[n, n];
        int leftToRightSum = 0;
        int rightToLeftSum = 0;

        Console.WriteLine("\nEnter the elements of the matrix:");

        // Input 
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"Element [{i + 1},{j + 1}]: ");
                matrix[i, j] = int.Parse(Console.ReadLine());
            }
        }

        // Calculate 
        for (int i = 0; i < n; i++)
        {
            leftToRightSum += matrix[i, i];              // Top-left to bottom-right
            rightToLeftSum += matrix[i, n - 1 - i];       // Top-right to bottom-left
        }

        int difference = Math.Abs(leftToRightSum - rightToLeftSum);

        // Output
        Console.WriteLine($"\nLeft-to-Right Diagonal Sum: {leftToRightSum}");
        Console.WriteLine($"Right-to-Left Diagonal Sum: {rightToLeftSum}");
        Console.WriteLine($"Absolute Difference: {difference}");
    }
}
