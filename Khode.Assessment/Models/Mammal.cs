using Khode.Assessment.Interfaces;

namespace Kohde.Assessment.Models;
public abstract class Mammal: IIdentityDetails
{
    public string Name { get; set; } = "Default Name";
    
    public int Age { get; set; } = 0;

    public abstract string GetDetails();
}