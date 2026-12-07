using BPCalculator;
namespace UnitTests;

[TestClass]
public sealed class BloodPressureTests
{
    [TestMethod]
    // Low
    [DataRow(70, 40, BPCategory.Low)]        // absolute minimum
    [DataRow(89, 59, BPCategory.Low)]        // just below Ideal boundary
    // Ideal
    [DataRow(90, 60, BPCategory.Ideal)]      // lower boundary (inclusive)
    [DataRow(119, 79, BPCategory.Ideal)]     // upper edge
    [DataRow(90, 50, BPCategory.Ideal)]      // systolic alone pushes into Ideal
    // PreHigh
    [DataRow(120, 70, BPCategory.PreHigh)]   // systolic boundary
    [DataRow(110, 80, BPCategory.PreHigh)]   // diastolic boundary
    [DataRow(130, 50, BPCategory.PreHigh)]   // your original case
    [DataRow(139, 89, BPCategory.PreHigh)]   // upper edge
    // High
    [DataRow(140, 70, BPCategory.High)]      // systolic boundary
    [DataRow(130, 90, BPCategory.High)]      // diastolic boundary
    [DataRow(190, 100, BPCategory.High)]     // absolute maximum
    
    public void Category_ReturnsExpectedCategory(int systolic, int diastolic, BPCategory expected)
    {
        var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };
        var actual = bp.Category;

        Assert.AreEqual(expected, actual, $"Failed for {systolic}/{diastolic}");
    }
}