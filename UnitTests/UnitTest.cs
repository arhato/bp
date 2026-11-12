using BPCalculator;
namespace TestProject;

[TestClass]
public sealed class UnitTest
{
    [TestMethod]
    public void TestHighBP()
    {
        var pressure = new BloodPressure()
        {
            Systolic = 190,
            Diastolic = 100,
        };

        BPCategory expected = BPCategory.High;
        BPCategory actual = pressure.Category;
        
        Assert.AreEqual(expected, actual);
    }
    
    [TestMethod]
    public void TestLowBP()
    {
        var pressure = new BloodPressure()
        {
            Systolic = 70,
            Diastolic = 40,
        };

        BPCategory expected = BPCategory.Low;
        BPCategory actual = pressure.Category;
        
        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void TestPreBP()
    {
        var pressure = new BloodPressure()
        {
            Systolic = 130,
            Diastolic = 50,
        };

        BPCategory expected = BPCategory.PreHigh;
        BPCategory actual = pressure.Category;
        
        Assert.AreEqual(expected, actual);
    }
    
}