namespace Khode.Assessment.Helpers;

public class HelperMethods
{
    public static int GetFirstEvenValue(List<int> numbers)
    {
        // RETURN THE FIRST EVEN NUMBER IN THE SEQUENCE
        /*
         * ============================================
         *  I would just use Find for this use case. It's specific to .NET Lists, and a little bit faster
         *  First/FirstOrDefault rather, is LINQ and is compatible with IEnumerable (more future proof)
         * ============================================
         */
        var first = numbers.FirstOrDefault(x => x % 2 == 0);
        return first;
    }

    public static string GetSingleStringValue(List<string> stringList)
    {
        // THE OUTPUT MUST RENDER THE FIRST ITEM THAT CONTAINS AN 'a' INSIDE OF IT
        /*
         * ============================================
         *  Same as before
         *  Here we just use Contains to check the content of a string for a specific occurrence.
         * ============================================
         */
        var first = stringList.FirstOrDefault(x => x.Contains('a'));
        return first;
    }
    
    public static TResult GenericTester<T, TResult>(Func<T, TResult> func, T instance) 
        where T : class, new()
    {
        if (instance is null)
        {
            instance = new T();
        }

        return func(instance);
    }
}