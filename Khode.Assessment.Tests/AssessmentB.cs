using System.Diagnostics;

namespace Khode.Assessment.Tests;
[TestClass]
public class AssessmentB
{
    [TestMethod]
    public void PerformanceTest()
    {
        // check whether the performance has increased
        var s = new Stopwatch();
        s.Start();
        Khode.Assessment.Assessments.AssessmentB.PerformanceTest();
        s.Stop();
        Trace.TraceInformation("Performance: {0}ms", s.ElapsedMilliseconds);
        Assert.IsTrue(s.ElapsedMilliseconds < 1000, "Elapsed Milliseconds greater than 1 second indicates slow performance");
    }
}