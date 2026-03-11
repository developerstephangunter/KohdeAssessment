using Kohde.Assessment.Models;

namespace Khode.Assessment.Assessments;

public class AssessmentA
{
    public static void Run()
    {
        /*
        * ===========================================================================
        * This is tricky, because of preference I could go either way.
        * Object initializer, or constructor. I went with object initializer,
        * as we don't need to initialize complex services/properties in Human/Dog/Cat
        * (And is more readable in my opinion)
        * ===========================================================================
        */
        var human = new Human { Name = "John", Age = 35, Gender = Gender.Male };
        Console.WriteLine("Assessment A: "+human.GetDetails());

        var dog = new Dog { Name = "Walter", Age = 7, Food = "Epol" };
        Console.WriteLine("Assessment A: "+dog.GetDetails());

        var cat = new Cat { Name = "Snowball", Age = 35, Food = "Whiskers" };
        Console.WriteLine("Assessment A: "+cat.GetDetails());
    }
}