using Khode.Assessment.Assessments;
using Khode.Assessment.Interfaces;

namespace Khode.Assessment;

public class App
{
    private readonly IDeviceProcessor _deviceProcessor;
    private readonly IDevice _device;

    public App(IDeviceProcessor deviceProcessor, IDevice device)
    {
        _deviceProcessor = deviceProcessor;
        _device = device;
    }

    public void Run()
    {
        AssessmentA.Run();
        AssessmentB.Run();
        AssessmentC.Run();
        AssessmentD.Run();
        AssessmentE.Run();
        AssessmentF.Run();
        AssessmentG.Run();
        AssessmentH.Run();
        Dungeon.Run();
        //IoC.Run(); Run only at program start, and in test suite

    }
}