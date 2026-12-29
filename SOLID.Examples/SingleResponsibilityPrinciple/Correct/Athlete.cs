
namespace SOLID.Examples.SingleResponsibilityPrinciple.Correct
{
    public class Athlete
    {
        public string Name { get; set; } = "";
        public List<double> Results { get; } = new();
    }

    public class AthleteStatistics
    {
        public double AverageResult(Athlete athlete) => athlete.Results.Average();
    }

    public class AthleteRepository
    {
        public void Save(Athlete athlete) =>
            File.WriteAllText($"{athlete.Name}.txt", string.Join(",", athlete.Results));
    }

    public class AthleteReportPrinter
    {
        public void Print(Athlete athlete, double average) =>
            Console.WriteLine($"{athlete.Name}: średnia {average}");
    }
}
