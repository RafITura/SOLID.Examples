
namespace SOLID.Examples.InterfaceSegregationPrinciple.Violation
{
    public interface IAthlete
    {
        void Run();
        void Swim();
        void Cycle();
    }

    public class Sprinter : IAthlete
    {
        public void Run() => Console.WriteLine("Run");
        public void Swim() => throw new NotImplementedException();
        public void Cycle() => throw new NotImplementedException();
    }
}
