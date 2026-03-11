using Kohde.Assessment.Models;

namespace Khode.Assessment.Assessments;

public class AssessmentD
{
    public static void Run()
    {
        // there are multiple corrections required!!
        // correct the following statement(s)
        
        /*
            * ============================================
            *  We don't need unnecessary complexity here, as the dog class doesn't need IDisposible
            *  to manage resource cleanup.
            *  You can however extend IDisposible in the Dog class and add a Dispose method.
            * ============================================
            */
        var bulldog = new Dog {Name = "FatDog",Age = 2,Food = "Pizza"};
        Console.WriteLine("Assessment D: "+bulldog.GetDetails());
    }
}