using Khode.Assessment.Interfaces;

namespace Khode.Assessment.Services;

public class SamsungDevice : IDevice
{
    public string DeviceCode { get; private set; }

    public SamsungDevice()
    {
        this.DeviceCode = "Samsung";
    }
}