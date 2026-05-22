using System;
using System.Collections.Generic;
using System.Text;

namespace Exercises_6
{
    internal class Part2
    {
        static void Main()
        {
            // Bubble Sort
            int[] numbers = new int[10];

            Console.WriteLine("Enter 10 integers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Number " + (i + 1) + ": ");
                numbers[i] = int.Parse(Console.ReadLine()!);
            }

            BubbleSort(numbers);

            Console.WriteLine("\nSorted Array:");

            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }

            Console.WriteLine();

            // Linear Search
            Console.Write("\nEnter a sentence: ");
            string sentence = Console.ReadLine()!;

            Console.Write("Enter a word to search: ");
            string word = Console.ReadLine()!;

            string[] words = sentence.Split(' ');

            int position = LinearSearch(words, word);

            if (position != -1)
                Console.WriteLine("Word found at position: " + position);
            else
                Console.WriteLine("Word not found.");
        }

        // Bubble Sort
        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        // Linear Search
        static int LinearSearch(string[] arr, string word)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Equals(word, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }
    }
}
