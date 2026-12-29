
namespace SOLID.Examples.DependencyInversionPrinciple.Violation
{
    public class GarminWatch
    {
        public int GetHeartRate() => 140;
    }

    public class Athlete
    {
        private readonly GarminWatch _watch = new();

        public void CheckPulse() => Console.WriteLine(_watch.GetHeartRate());
    }
}
