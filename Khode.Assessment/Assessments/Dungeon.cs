using Khode.Assessment.Extensions;
using Kohde.Assessment.Models;

namespace Khode.Assessment.Assessments;

public class Dungeon
{
    public static void Run()
    {
        // > UNCOMMENT THE CODE BELOW AND CREATE A METHOD SO THAT THE FOLLOWING CODE WILL WORK
        // > DECLARE ALL THE METHODS WITHIN THE PROGRAM CLASS !!
        // > DO NOT ALTER THE EXISTING CODE
            
        const string abc = "asduqwezxc";
        foreach (var vowel in abc.SelectOnlyVowels())
        {
            Console.WriteLine("Dungeon: {0}", vowel);
        }
        // < REQUIRED OUTPUT => a u e

        // > UNCOMMENT THE CODE BELOW AND CREATE A METHOD SO THAT THE FOLLOWING CODE WILL WORK
        // > DECLARE ALL THE METHODS WITHIN THE PROGRAM CLASS !!
        // > DO NOT ALTER THE EXISTING CODE
            
        List<Dog> dogs = new List<Dog>
        {
            new Dog {Age = 8, Name = "Max"},
            new Dog {Age = 3, Name = "Rocky"},
            new Dog {Age = 9, Name = "XML"}
        };

        var foo = dogs.CustomWhere(x => x.Age > 6 && x.Name.SelectOnlyVowels().Any());
        foreach (var d in foo)
        {
            Console.WriteLine("Dungeon: "+d.GetDetails());
        }

        // < DOGS REQUIRED OUTPUT =>
        //      Name: Max Age: 8
             
        List<Cat> cats = new List<Cat>
        {
            new Cat {Age = 1, Name = "Capri"},
            new Cat {Age = 8, Name = "Cara"},
            new Cat {Age = 3, Name = "Captain Hooks"}
        };

        var bar = cats.CustomWhere(x => x.Age <= 4);
        foreach (var ct in bar)
        {
            Console.WriteLine("Dungeon: "+ct.GetDetails());
        }
    }
}