using System;
using System.Collections.Generic;

namespace Assignment_4._3._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input array size
            Console.Write("Input the number of elements to be stored in the array: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[n];

            // Input array elements
            Console.WriteLine($"Input {n} elements in the array:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"element - {i} : ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            // Dictionary to store frequency of each element
            Dictionary<int, int> frequency = new Dictionary<int, int>();

            foreach (int num in arr)
            {
                if (frequency.ContainsKey(num))
                {
                    frequency[num]++;
                }
                else
                {
                    frequency[num] = 1;
                }
            }

            // Display unique elements
            Console.WriteLine("\nThe unique elements found in the array are:");
            foreach (var item in frequency)
            {
                if (item.Value == 1)
                {
                    Console.WriteLine(item.Key);
                }
            }
        }
    }
}
