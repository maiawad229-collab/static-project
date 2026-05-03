using System;
using System.Linq;
using System.Collections.Generic;

class FullStatisticsProgram
{
    static void Main()
    {
        int[] data = {115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193,
                      188, 199, 62, 109, 105, 183, 110};

        Array.Sort(data);
        int n = data.Length;

        // Mean
        double mean = data.Average();

        // Median
        double median = (n % 2 == 0) ? (data[n / 2] + data[n / 2 - 1]) / 2.0 : data[n / 2];

        // Mode
        var modeGroup = data.GroupBy(x => x)
                            .OrderByDescending(g => g.Count())
                            .First();
        int mode = modeGroup.Key;

        // Variance
        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();

        // Standard Deviation
        double stdDev = Math.Sqrt(variance);

        // Percentiles
        double P20 = Percentile(data, 20);
        double P50 = Percentile(data, 50);

        // Quartiles
        double Q1 = Percentile(data, 25);
        double Q2 = Percentile(data, 50);
        double Q3 = Percentile(data, 75);

        // Range
        int range = data.Max() - data.Min();

        // IQR
        double IQR = Q3 - Q1;

        // Sum
        int sum = data.Sum();

        // Outlier bounds
        double lowerBound = Q1 - 1.5 * IQR;
        double upperBound = Q3 + 1.5 * IQR;

        // ================= OUTPUT =================
        Console.WriteLine("===== Statistics =====");
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("Standard Deviation = " + stdDev);
        Console.WriteLine("P20 = " + P20);
        Console.WriteLine("P50 = " + P50);
        Console.WriteLine("Q1 = " + Q1);
        Console.WriteLine("Q2 = " + Q2);
        Console.WriteLine("Q3 = " + Q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("IQR = " + IQR);
        Console.WriteLine("Sum = " + sum);

        Console.WriteLine("\n===== Outliers =====");
        foreach (int num in data)
        {
            if (num < lowerBound || num > upperBound)
            {
                Console.WriteLine(num);
            }
        }
    }

    // Percentile function
    static double Percentile(int[] sortedData, double percentile)
    {
        double index = (percentile / 100.0) * (sortedData.Length - 1);
        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);

        if (lower == upper)
            return sortedData[lower];

        return sortedData[lower] + (index - lower) * (sortedData[upper] - sortedData[lower]);
    }
}