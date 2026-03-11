using Kohde.Assessment.Models;

namespace Khode.Assessment.Assessments;

public class AssessmentE
{
    public static DisposableObject DisposeSomeObject()
    {
        // IMPROVE THE FOLLOWING PIECE OF CODE
        // as well as the PerformSomeLongRunningOperation method
        using (var disposableObject = new DisposableObject())
        {
            disposableObject.PerformSomeLongRunningOperation();
            disposableObject.RaiseEvent("raised event");
            return disposableObject; 
        }
    }
    public static void Run()
    {
        DisposeSomeObject();
    }
}