using System;
using System.Collections.Generic;

    class Program
    {
        static void Main(string[] args)
        {
            // 1. One-dimensional array of strings
            string[] stringArray = { "Apple", "Banana", "Cherry", "Date", "Elderberry" };

            Console.WriteLine("String Array:");
            DisplayArray(stringArray);

            Console.Write("Select an index for the string array: ");
            int stringIndex = GetValidIndex(stringArray.Length);
            if (stringIndex != -1)
                Console.WriteLine($"You selected: {stringArray[stringIndex]}");
            else
                Console.WriteLine("Invalid index! No such element in the string array.");

            Console.WriteLine();

            // 2. One-dimensional array of integers
            int[] intArray = { 10, 20, 30, 40, 50 };

            Console.WriteLine("Integer Array:");
            DisplayArray(intArray);

            Console.Write("Select an index for the integer array: ");
            int intIndex = GetValidIndex(intArray.Length);
            if (intIndex != -1)
                Console.WriteLine($"You selected: {intArray[intIndex]}");
            else
                Console.WriteLine("Invalid index! No such element in the integer array.");

            Console.WriteLine();

            // 3. List of strings
            List<string> stringList = new List<string> { "Red", "Green", "Blue", "Yellow", "Purple" };

            Console.WriteLine("String List:");
            DisplayList(stringList);

            Console.Write("Select an index for the string list: ");
            int listIndex = GetValidIndex(stringList.Count);
            if (listIndex != -1)
                Console.WriteLine($"You selected: {stringList[listIndex]}");
            else
                Console.WriteLine("Invalid index! No such element in the string list.");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Displays elements of an array.
        /// </summary>
        static void DisplayArray<T>(T[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine($"[{i}] {array[i]}");
            }
        }

        /// <summary>
        /// Displays elements of a list.
        /// </summary>
        static void DisplayList<T>(List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"[{i}] {list[i]}");
            }
        }

        /// <summary>
        /// Gets a valid index from the user. Returns -1 if invalid.
        /// </summary>
        static int GetValidIndex(int length)
        {
            string input = Console.ReadLine();
            if (int.TryParse(input, out int index))
            {
                if (index >= 0 && index < length)
                    return index;
            }
            return -1; // Invalid index
        }
    }

