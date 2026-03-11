using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Khode.Assessment.Tests;

[TestClass]
public class AssessmentH
{
    [TestMethod]
    public void ReflectionTest()
    {
        var withReflection = Khode.Assessment.Assessments.AssessmentH.CallMethodWithReflection();
        Assert.IsTrue(!string.IsNullOrEmpty(withReflection), "Indicates whether the method was implemented correctly");                        
    }
}
