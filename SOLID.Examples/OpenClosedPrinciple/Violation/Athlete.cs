
namespace SOLID.Examples.OpenClosedPrinciple.Violation
{
    public class Athlete
    {
        public string Sport { get; set; } = "";

        public double CaloriesBurned(double hours) => Sport switch
        {
            "Running" => 600 * hours,
            "Swimming" => 500 * hours,
            "Cycling" => 450 * hours,
            _ => throw new NotSupportedException()
        };
    }
}
