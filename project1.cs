// Program 1: Statistics Calculator
using System;
using System.Collections.Generic;
using System.Linq;

class StatisticsCalculator
{
    static void Main()
    {
        double[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
        int n = numbers.Length;

        Console.WriteLine("=== Statistics for Given Data ===\n");

        // (i) Mean
        double mean = numbers.Average();
        Console.WriteLine($"(i)   Mean               = {mean:F4}");

        // (ii) Mode
        var mode = numbers.GroupBy(x => x)
                          .OrderByDescending(g => g.Count())
                          .First().Key;
        Console.WriteLine($"(ii)  Mode               = {mode}");

        // (iii) Median
        double[] sorted = numbers.OrderBy(x => x).ToArray();
        double median;
        if (n % 2 == 0)
            median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
        else
            median = sorted[n / 2];
        Console.WriteLine($"(iii) Median             = {median}");

        // (iv) Variance
        double variance = numbers.Select(x => Math.Pow(x - mean, 2)).Sum() / n;
        Console.WriteLine($"(iv)  Variance           = {variance:F4}");

        // (v) P20 (20th Percentile)
        double p20 = Percentile(sorted, 20);
        Console.WriteLine($"(v)   P20                = {p20}");

        // (vi) P50 (50th Percentile = Median)
        double p50 = Percentile(sorted, 50);
        Console.WriteLine($"(vi)  P50                = {p50}");

        // (vii) Third Quartile (Q3 = P75)
        double q3 = Percentile(sorted, 75);
        Console.WriteLine($"(vii) Third Quartile(Q3) = {q3}");

        // (viii) Second Quartile (Q2 = Median = P50)
        double q2 = Percentile(sorted, 50);
        Console.WriteLine($"(viii)Second Quartile(Q2)= {q2}");

        // (ix) Third Quartile (repeated as Q3)
        Console.WriteLine($"(ix)  Third Quartile(Q3) = {q3}");

        // (x) Range
        double range = sorted[n - 1] - sorted[0];
        Console.WriteLine($"(x)   Range              = {range}");

        // (xi) Interquartile Range (IQR)
        double q1 = Percentile(sorted, 25);
        double iqr = q3 - q1;
        Console.WriteLine($"(xi)  Interquartile Range= {iqr}");

        // (xii) Standard Deviation
        double stdDev = Math.Sqrt(variance);
        Console.WriteLine($"(xii) Standard Deviation = {stdDev:F4}");

        // (xiii) Summation of Divisions (sum / n = mean)
        double sumDiv = numbers.Sum() / n;
        Console.WriteLine($"(xiii)Summation/Divisions= {sumDiv:F4}");
    }

    static double Percentile(double[] sorted, double percent)
    {
        double index = (percent / 100.0) * (sorted.Length - 1);
        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);
        if (lower == upper) return sorted[lower];
        return sorted[lower] + (index - lower) * (sorted[upper] - sorted[lower]);
    }
}0
