
namespace SOLID.Examples.SingleResponsibilityPrinciple.Violation
{
    internal class Athlete
    {
        public string Name { get; set; } = "";
        public List<double> Results { get; } = new();

        public double AverageResult() => Results.Average();

        public void SaveToFile() =>
            File.WriteAllText($"{Name}.txt", string.Join(",", Results));

        public void PrintReport() =>
            Console.WriteLine($"{Name}: average {AverageResult()}");
    }
}
