namespace Kohde.Assessment.Models;
public class Dog: Mammal
{
    public string Food { get; set; }

    public override string GetDetails()
    {
        return $"Name: {Name} Age: {Age}";
    }
}