namespace Kohde.Assessment.Models;
public class Human: Mammal
{
    public Gender Gender { get; set; }

    public override string GetDetails()
    {
        return $"Name: {Name} Age: {Age} Gender: {Gender.ToString()}";
    }

    public override string ToString()
    {
        return this.GetDetails();
    }
}