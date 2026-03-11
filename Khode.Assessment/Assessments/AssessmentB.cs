using System.Text;

namespace Khode.Assessment.Assessments;

public class AssessmentB
{
    public static void PerformanceTest()
    {
        /*
        * ==============================================================================================================
        *  Using a string builder is more efficient because it doesn't create a new string everytime you append content
        *  Adding a capacity beforehand also reduces time by removing the need to resize
        * I found that adding the capacity beforehand provides a 16% improvement
        * ==============================================================================================================
        */
        var someLongDataString = string.Empty;
        const int sLen = 30, loops = 500000; // YOU MAY NOT CHANGE THE NUMBER OF LOOPS IN ANY WAY !!
        var sBuilder = new StringBuilder(sLen * loops);
        var source = new string('X', sLen);

        // DO NOT CHANGE THE ACTUAL FOR LOOP IN ANY WAY !!
        // in other words, you may not change: for (INITIALIZATION; CONDITION; INCREMENT/DECREMENT)
        for (var i = 0; i < loops; i++)
        {
            sBuilder.Append(source);
        }

        someLongDataString = sBuilder.ToString();
        Console.WriteLine("Assessment B: "+someLongDataString.Length);
    }
    public static void Run()
    {
        PerformanceTest();
    }
}