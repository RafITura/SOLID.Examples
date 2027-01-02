using System.Globalization;

namespace SOLID.Examples.SingleResponsibilityPrinciple.Violation
{
    internal class Athlete
    {
        public string Name { get; set; } = "";
        public List<double> Results { get; } = new();

        public double? AverageResult() => Results.Count == 0 ? null : Results.Average();

        public void SaveToFile() =>
            File.WriteAllText($"{Name}.txt", string.Join(",", Results.Select(r => r.ToString(CultureInfo.InvariantCulture))));

        public void PrintReport() =>
            Console.WriteLine($"{Name}: average {AverageResult()?.ToString() ?? "no results"}");
    }
}
