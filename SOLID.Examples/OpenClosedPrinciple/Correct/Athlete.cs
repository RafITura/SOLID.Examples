
namespace SOLID.Examples.OpenClosedPrinciple.Correct
{
    public abstract class Athlete
    {
        public abstract double CaloriesBurned(double hours);
    }

    public class Runner : Athlete
    {
        public override double CaloriesBurned(double hours) => 600 * hours;
    }

    public class Swimmer : Athlete
    {
        public override double CaloriesBurned(double hours) => 500 * hours;
    }

    // Extension: new class, without changes to existing code
    public class Cyclist : Athlete
    {
        public override double CaloriesBurned(double hours) => 450 * hours;
    }
}
