
class Program
{
    static void Main()
    {
        Console.WriteLine("Choose a SOLID principle (S, O, L, I, D):");
        string choice = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

        switch (choice)
        {
            case "S":
                Console.WriteLine("Single Responsibility: a class should have only one reason to change.");
                Console.WriteLine("Example: Athlete stores data, AthleteRepository saves it.");
                break;

            case "O":
                Console.WriteLine("Open/Closed: open for extension, closed for modification.");
                Console.WriteLine("Example: add a new Cyclist class instead of editing a switch in Athlete.");
                break;

            case "L":
                Console.WriteLine("Liskov Substitution: a subclass must work wherever its base class is expected.");
                Console.WriteLine("Example: InjuredAthlete should not throw an exception in Compete().");
                break;

            case "I":
                Console.WriteLine("Interface Segregation: don't force a class to implement methods it doesn't use.");
                Console.WriteLine("Example: Sprinter implements IRunner, not ISwimmer or ICyclist.");
                break;

            case "D":
                Console.WriteLine("Dependency Inversion: depend on abstractions, not concrete classes.");
                Console.WriteLine("Example: Athlete depends on IHeartRateMonitor, not GarminWatch.");
                break;

            default:
                Console.WriteLine("Unknown choice. Please enter S, O, L, I or D.");
                break;
        }
    }
}