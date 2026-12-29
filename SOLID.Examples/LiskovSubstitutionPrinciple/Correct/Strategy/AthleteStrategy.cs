
namespace SOLID.Examples.LiskovSubstitutionPrinciple.Correct.Strategy
{
    // Strategy
    public interface ICalorieStrategy
    {
        double Calculate(double hours);
    }

    // Concrete strategies
    public class RunningStrategy : ICalorieStrategy
    {
        public double Calculate(double hours) => 600 * hours;
    }

    public class SwimmingStrategy : ICalorieStrategy
    {
        public double Calculate(double hours) => 500 * hours;
    }

    // Context: closed for modification
    public class Athlete
    {
        public string Name { get; }
        public ICalorieStrategy Strategy { get; set; }

        public Athlete(string name, ICalorieStrategy strategy)
        {
            Name = name;
            Strategy = strategy;
        }

        public double CaloriesBurned(double hours) => Strategy.Calculate(hours);
    }

    // Extension: new class, without changes to existing code
    public class CyclingStrategy : ICalorieStrategy
    {
        public double Calculate(double hours) => 450 * hours;
    }

}
