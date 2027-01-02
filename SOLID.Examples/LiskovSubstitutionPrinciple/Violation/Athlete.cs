
namespace SOLID.Examples.LiskovSubstitutionPrinciple.Violation
{
    public class Athlete
    {
        public virtual void Compete() => Console.WriteLine("Starts competing");
    }

    public class InjuredAthlete : Athlete
    {
        public override void Compete() =>
            throw new InvalidOperationException("Athlete is injured");
    }

    // will throw InvalidOperationException in foreach (Athlete a in athletes) a.Compete();
}
