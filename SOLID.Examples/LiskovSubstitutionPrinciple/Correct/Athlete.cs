namespace SOLID.Examples.LiskovSubstitutionPrinciple.Correct
{
    public class Athlete
    {
        public string Name { get; set; } = "";
    }

    public interface ICompetitor
    {
        void Compete();
    }

    public class ActiveAthlete : Athlete, ICompetitor
    {
        public void Compete() => Console.WriteLine($"{Name} starts competing");
    }

    public class InjuredAthlete : Athlete
    {
        public void Rehabilitate() => Console.WriteLine($"{Name} is undergoing rehabilitation");
    }

    // foreach (ICompetitor c in competitors) c.Compete();
}
