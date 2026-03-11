using Khode.Assessment.Helpers;
using Kohde.Assessment.Models;

namespace Khode.Assessment.Assessments;

public class AssessmentF
{
    public static void ShowSomeHumanInformation(Human human)
    {
        Console.WriteLine("Assessment F: "+human.GetDetails());
    }

    public static void ShowSomeMammalInformation<T>(T mammal)
    where T : Mammal
    {
        Console.WriteLine("Assessment F: "+mammal.GetDetails());
    }        

    public static void ShowSomeDogInformation(Dog dog)
    {
        Console.WriteLine("Assessment F: "+dog.GetDetails());
    }

    public static void ShowSomeCatInformation(Cat cat)
    {
        Console.WriteLine("Assessment F: "+cat.GetDetails());
    }
    public static void Run()
    {
        // # SECTION A #
        // by making use of generics improve the implementation of the following methods
        // output must still render as: Name: [name] Age: [age]
        // THE METHOD THAT YOU CREATE MUST BE STATIC AND DECLARED IN THE PROGRAM CLASS
        // NB!! PLEASE NAME THE METHOD: ShowSomeMammalInformation
        var human = new Human{ Name = "John", Age = 35, Gender = Gender.Male };
        var dog = new Dog { Name = "Walter", Age = 7, Food = "Epol" };
        var cat = new Cat { Name = "Snowball", Age = 35, Food = "Whiskers" };
        ShowSomeMammalInformation(human);
        ShowSomeHumanInformation(human);
        ShowSomeDogInformation(dog);
        ShowSomeCatInformation(cat);


        // # SECTION B #
        // BY MAKING USE OF REFLECTION (amongst other things):
        //      => create a method so that the below code snippet will work:
        //      => place a constraint on the new method, so that a new instance will be created when 'dog' is null
        //      => thus is dog = null, the method should create a new instance an not fail

        // UNCOMMENT THE FOLLOWING PIECE OF CODE - IT WILL CAUSE A COMPILER ERROR - BECAUSE YOU HAVE TO CREATE THE METHOD

        /*
            * ============================================
            *  Generic implementation to get information
            *  with a null object to test
            * ============================================
            */
        var a = HelperMethods.GenericTester(walter => walter.GetDetails(), dog);
        Console.WriteLine("Assessment F: Result A: {0}", a);
        var b = HelperMethods.GenericTester(snowball => snowball.Age, cat);
        Console.WriteLine("Assessment F: Result B: {0}", b);
        Dog nullDog =  null;
        var c = HelperMethods.GenericTester(ghost => ghost.GetDetails(), nullDog);
        Console.WriteLine("Assessment F: Result C: {0}", c);
    }
}