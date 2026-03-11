using Khode.Assessment.Helpers;
namespace Khode.Assessment.Assessments;

public class AssessmentC
{
    public static void Run()
    {
        // correct the following LINQ statement found in their respective methods
        var numbers = new List<int>()
        {
            1, 4, 5, 9, 11, 15, 20, 27, 34, 55 // you may not change the numbers
        };
        // the following method must return the first even number - as suggested by it's name
        var firstValue = HelperMethods.GetFirstEvenValue(numbers);
        Console.WriteLine("Assessment C: First Number: " + firstValue);

        var strings = new List<string>()
        {
            "John", "Jane", "Sarah", "Pete", "Anna"
        };
        // the following method must return the first name which contains an 'a'
        var strValue = HelperMethods.GetSingleStringValue(strings);
        Console.WriteLine("Assessment C: Single String: " + strValue);
    }
}