namespace Khode.Assessment.Assessments;

public class AssessmentH
{
    public static string DisplaySomeStuff<T>(T toDisplay) where T : class
    {
        return string.Format("Assessment H: Here it is: {0}", toDisplay);
    }
    public static string CallMethodWithReflection()
    {
        /*
         * ============================================
         *  Locate the method in Program file by name.
         *  Ensure generic definition
         *  Dynamically invoke method with parameter array
         * ============================================
         */
        var method = typeof(AssessmentH)
            .GetMethod("DisplaySomeStuff")
            ?.MakeGenericMethod(typeof(string));
        var result = method?.Invoke(null, new object[] { "Reflection" });

        return (string)result;
    }
    public static void Run()
    {
        try
        {
            // REFLECTION TEST .... NAVIGATE TO THE BELOW METHOD TO GET ALL THE INSTRUCTIONS
            var res = CallMethodWithReflection();
            Console.WriteLine("Method call with reflection: {0}", res);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}