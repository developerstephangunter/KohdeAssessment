using Khode.Assessment;
using Khode.Assessment.Assessments;
using Khode.Assessment.Interfaces;
using Khode.Assessment.Services;
using Microsoft.Extensions.DependencyInjection;
public static class Program
{
    public static void Main()
    {
        var services = IoC.ConfigureServices();
        services.GetRequiredService<App>().Run();
    }
}