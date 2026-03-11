namespace Khode.Assessment.Assessments;

public class AssessmentG
{
    public static void CatchAndRethrowExplicitly()
    {
        /*
            * ============================================
            *  Intention here feels a bit unclear.
            *  try catch with "e" will create new exception context and clear the stack trace
            *  With no useful handling in a catch, the try/catch block isn't needed
            * ============================================
            */
        ThrowException();
    }
    private static void ThrowException()
    {
        throw new ArithmeticException("illegal expression - was this picked up??");
    }
    public static void Run()
    {
        try
        {
            CatchAndRethrowExplicitly();
        }
        catch (ArithmeticException e)
        {
            Console.WriteLine("Assessment G: Implicitly specified:{0}{1}", Environment.NewLine, e.StackTrace);
        }
    }
}