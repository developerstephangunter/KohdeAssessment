using System.Text;

namespace Khode.Assessment.Extensions;

public static class StringExtensions
{
    public static IEnumerable<char> SelectOnlyVowels(this IEnumerable<char> str)
    {
        if (!str.Any())
        {
            return string.Empty;
        }
        
        var sb = new StringBuilder();
        var vowels = "aeiou";
        foreach (var character in str)
        {
            if (vowels.Contains(character))
            {
                sb.Append(character);
            }
        }
        return sb.ToString();
    }

    public static IEnumerable<T> CustomWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        var List = new List<T>();
        foreach (var item in source)
        {
            if (predicate(item))
            {
                List.Add(item);
            }
        }
        return List;
    }
}