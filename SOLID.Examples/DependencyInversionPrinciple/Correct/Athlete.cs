
namespace SOLID.Examples.DependencyInversionPrinciple.Correct
{
    public interface IHeartRateMonitor
    {
        int GetHeartRate();
    }

    public class GarminWatch : IHeartRateMonitor
    {
        public int GetHeartRate() => 140;
    }

    public class PolarBand : IHeartRateMonitor
    {
        public int GetHeartRate() => 138;
    }

    public class Athlete
    {
        private readonly IHeartRateMonitor _monitor;

        public Athlete(IHeartRateMonitor monitor) => _monitor = monitor;

        public void CheckPulse() => Console.WriteLine(_monitor.GetHeartRate());
    }

    // var athlete = new Athlete(new PolarBand());
}
