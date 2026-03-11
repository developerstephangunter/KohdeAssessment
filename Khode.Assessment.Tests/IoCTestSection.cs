using System;
using Khode.Assessment.Assessments;
using Khode.Assessment.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kohde.Assessment.UnitTest
{
    [TestClass]
    public class IoCTestSection
    {
        private IServiceProvider _services;

        [TestInitialize]
        public void Setup()
        {
            _services = IoC.ConfigureServices();
        }

        [TestMethod]
        public void DependancyInjectionTest()
        {
            var deviceProcessor = _services.GetRequiredService<IDeviceProcessor>();
            Assert.IsNotNull(deviceProcessor, "IDeviceProcessor has not been implemented correctly");
            // call the GetDevicePrice method
            Console.WriteLine("Device Price: {0:C}", deviceProcessor.GetDevicePrice());
        }
    }
}
