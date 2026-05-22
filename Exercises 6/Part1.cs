namespace Exercises_6
{
    internal class Part1
    {
        static void Main(string[] args)
        {
            Random rd = new Random();

            int[] arr = new int[10];

            Console.WriteLine("Random Array:");

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rd.Next(1, 21);
                Console.Write(arr[i] + " ");
            }

            Console.WriteLine();

            Console.WriteLine("\nAverage = " + Average(arr));

            Console.Write("\nEnter value to check: ");
            int value = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Contains? " + Contains(arr, value));
            Console.WriteLine("Index = " + FindIndex(arr, value));

            Console.WriteLine("\nMax = " + MaxValue(arr));
            Console.WriteLine("Min = " + MinValue(arr));

            Console.WriteLine("\nReversed Array:");
            ReverseArray(arr);

            Console.WriteLine("\nDuplicate Values:");
            FindDuplicates(arr);

            Console.WriteLine("\nArray Without Duplicates:");
            RemoveDuplicates(arr);

            Console.Write("\nEnter value to remove: ");
            int removeValue = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Array After Removing:");
            RemoveElement(arr, removeValue);
        }

        // 1. Average
        static double Average(int[] arr)
        {
            int sum = 0;

            foreach (int x in arr)
                sum += x;

            return (double)sum / arr.Length;
        }

        // 2. Contains
        static bool Contains(int[] arr, int value)
        {
            foreach (int x in arr)
            {
                if (x == value)
                    return true;
            }

            return false;
        }

        // 3. Find Index
        static int FindIndex(int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                    return i;
            }

            return -1;
        }

        // 4. Remove Specific Element
        static void RemoveElement(int[] arr, int value)
        {
            bool found = false;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                {
                    found = true;
                    continue;
                }

                Console.Write(arr[i] + " ");
            }

            if (!found)
                Console.WriteLine("Value not found.");

            Console.WriteLine();
        }

        // 5. Maximum
        static int MaxValue(int[] arr)
        {
            int max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
            }

            return max;
        }

        // 5. Minimum
        static int MinValue(int[] arr)
        {
            int min = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                    min = arr[i];
            }

            return min;
        }

        // 6. Reverse Array
        static void ReverseArray(int[] arr)
        {
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }

            Console.WriteLine();
        }

        // 7. Find Duplicates
        static void FindDuplicates(int[] arr)
        {
            bool found = false;

            for (int i = 0; i < arr.Length; i++)
            {
                bool duplicate = false;

                for (int k = 0; k < i; k++)
                {
                    if (arr[i] == arr[k])
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (duplicate)
                    continue;

                int count = 0;

                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                        count++;
                }

                if (count > 1)
                {
                    Console.Write(arr[i] + " ");
                    found = true;
                }
            }

            if (!found)
                Console.Write("No duplicates.");

            Console.WriteLine();
        }

        // 8. Remove Duplicates
        static void RemoveDuplicates(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                bool duplicate = false;

                for (int j = 0; j < i; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (!duplicate)
                    Console.Write(arr[i] + " ");
            }

            Console.WriteLine();
        }
    }
}
