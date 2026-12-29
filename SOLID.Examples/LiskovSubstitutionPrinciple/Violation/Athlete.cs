
namespace SOLID.Examples.LiskovSubstitutionPrinciple.Violation
{
    public class Athlete
    {
        public virtual void Compete() => Console.WriteLine("Startuję w zawodach");
    }

    public class InjuredAthlete : Athlete
    {
        public override void Compete() =>
            throw new InvalidOperationException("Mam kontuzję");
    }

    // will throw InvalidOperationException in foreach (Athlete a in athletes) a.Compete();
}
