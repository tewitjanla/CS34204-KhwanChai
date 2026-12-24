using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_StudentID
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            Console.WriteLine("==================================================");
            Console.WriteLine("              SALES SUMMARY PROGRAM               ");
            Console.WriteLine("==================================================");
            Console.Write("Enter sales: ");
            string? input = Console.ReadLine();

            string rawInput = input ?? string.Empty;
            string[] tokens = rawInput.Split(',');

            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;

            foreach (string token in tokens)
            {
                string trimmed = token.Trim();
                if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) && amount > 0m)
                {
                    validSales.Add(amount);
                }
                else
                {
                    Console.WriteLine($"Invalid data: {(string.IsNullOrEmpty(trimmed) ? "0" : trimmed)}");
                    invalidCount++;
                }
            }

            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("==================================================");
                return;
            }

            decimal totalSales = 0m;
            decimal maxSales = validSales[0];
            decimal minSales = validSales[0];

            for (int i = 0; i < validSales.Count; i++)
            {
                decimal current = validSales[i];
                totalSales += current;
                if (current > maxSales)
                {
                    maxSales = current;
                }
                if (current < minSales)
                {
                    minSales = current;
                }
            }

            decimal averageSales = totalSales / validSales.Count;

            decimal[] originalArray = validSales.ToArray();
            decimal[] sortedArray = new decimal[originalArray.Length];
            Array.Copy(originalArray, sortedArray, originalArray.Length);
            Array.Sort(sortedArray);
            Array.Reverse(sortedArray);

            Console.WriteLine("----------- SALES SUMMARY -----------");
            Console.WriteLine($"Valid records   : {validSales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales     : {totalSales:F2}");
            Console.WriteLine($"Average sales   : {averageSales:F2}");
            Console.WriteLine($"Maximum sales   : {maxSales:F2}");
            Console.WriteLine($"Minimum sales   : {minSales:F2}");

            Console.WriteLine("Original sales:");
            PrintDecimalArray(originalArray);

            Console.WriteLine("Sorted sales (Descending):");
            PrintDecimalArray(sortedArray);

            Console.Write("Enter amount to search: ");
            string? searchInput = Console.ReadLine();
            int matchCount = 0;

            if (decimal.TryParse(searchInput?.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal searchAmount))
            {
                for (int i = 0; i < originalArray.Length; i++)
                {
                    if (originalArray[i] == searchAmount)
                    {
                        matchCount++;
                    }
                }
            }

            Console.WriteLine($"Found: {matchCount} record(s)");
            Console.WriteLine("==================================================");
        }

        static void PrintDecimalArray(decimal[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write($"{values[i]:F2}");
            }
            Console.WriteLine();
        }
    }
}