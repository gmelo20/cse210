using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = GetNumbersFromUser();

        int sum = ComputeSum(numbers);

        int max = FindMax(numbers);

        double average = ComputeAverage(sum, numbers.Count);

        Console.WriteLine($"The sum is: {sum}");
        Console.WriteLine($"The average is: {average}");
        Console.WriteLine($"The largest number is: {max}");
    }

    static List<int> GetNumbersFromUser()
    {
        List<int> numbers = new List<int>();

        Console.WriteLine("Enter numbers (0 to stop):");

        int number = -1;

        while (number != 0)
        {
            Console.Write("Enter number: ");
            number = int.Parse(Console.ReadLine());

            if (number != 0)
            {
                numbers.Add(number);
            }
        }

        return numbers;
    }

    static int ComputeSum(List<int> numbers)
    {
        int sum = 0;

        foreach (int num in numbers)
        {
            sum += num;
        }

        return sum;
    }

    static int FindMax(List<int> numbers)
    {
        int max = numbers[0];

        foreach (int num in numbers)
        {
            if (num > max)
            {
                max = num;
            }
        }

        return max;
    }

    static double ComputeAverage(int sum, int count)
    {
        return (double)sum / count;
    }
}