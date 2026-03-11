using Khode.Assessment.Extensions;
using Khode.Assessment.Interfaces;
using Khode.Assessment.Services;
using Kohde.Assessment.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Khode.Assessment.Assessments;

public class IoC
{
    public static IServiceProvider ConfigureServices()
    {
        return new ServiceCollection()
            .AddTransient<IDevice, SamsungDevice>()
            .AddTransient<IDeviceProcessor, DeviceProcessor>()
            .AddTransient<App>()
            .BuildServiceProvider();
    }
    public static IServiceProvider Run()
    {
        return ConfigureServices();
    }
}