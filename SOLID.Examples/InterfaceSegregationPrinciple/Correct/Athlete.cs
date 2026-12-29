
namespace SOLID.Examples.InterfaceSegregationPrinciple.Correct
{
    public interface IRunner { void Run(); }
    public interface ISwimmer { void Swim(); }
    public interface ICyclist { void Cycle(); }

    public class Sprinter : IRunner
    {
        public void Run() => Console.WriteLine("Run");
    }

    public class Triathlete : IRunner, ISwimmer, ICyclist
    {
        public void Run() => Console.WriteLine("Run");
        public void Swim() => Console.WriteLine("Swim");
        public void Cycle() => Console.WriteLine("Cycle");
    }
}
