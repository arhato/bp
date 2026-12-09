using BPCalculator;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using BPCalculator.Pages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace UnitTests;

[TestClass]
public sealed class BloodPressureTests
{
    [TestMethod]
    // Low
    [DataRow(70, 40, BPCategory.Low)] // absolute minimum
    [DataRow(89, 59, BPCategory.Low)] // just below Ideal boundary
    // Ideal
    [DataRow(90, 60, BPCategory.Ideal)] // lower boundary (inclusive)
    [DataRow(119, 79, BPCategory.Ideal)] // upper edge
    [DataRow(90, 50, BPCategory.Ideal)] // systolic alone pushes into Ideal
    // PreHigh
    [DataRow(120, 70, BPCategory.PreHigh)] // systolic boundary
    [DataRow(110, 80, BPCategory.PreHigh)] // diastolic boundary
    [DataRow(130, 50, BPCategory.PreHigh)] // your original case
    [DataRow(139, 89, BPCategory.PreHigh)] // upper edge
    // High
    [DataRow(140, 70, BPCategory.High)] // systolic boundary
    [DataRow(130, 90, BPCategory.High)] // diastolic boundary
    [DataRow(190, 100, BPCategory.High)] // absolute maximum
    public void Category_ReturnsExpectedCategory(int systolic, int diastolic, BPCategory expected)
    {
        var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };
        var actual = bp.Category;

        Assert.AreEqual(expected, actual, $"Failed for {systolic}/{diastolic}");
    }

    [TestClass]
    public sealed class BloodPressureValidationTests
    {
        private static bool IsValid(BloodPressure bp) =>
            Validator.TryValidateObject(bp, new ValidationContext(bp), new List<ValidationResult>(),
                validateAllProperties: true);

        [TestMethod]
        [DataRow(70, 40, DisplayName = "Lower limits are valid")]
        [DataRow(190, 100, DisplayName = "Upper limits are valid")]
        public void Range_ValuesWithinLimits_AreValid(int systolic, int diastolic)
        {
            Assert.IsTrue(IsValid(new BloodPressure { Systolic = systolic, Diastolic = diastolic }));
        }

        [TestMethod]
        [DataRow(69, 50, DisplayName = "Systolic below 70")]
        [DataRow(191, 50, DisplayName = "Systolic above 190")]
        [DataRow(120, 39, DisplayName = "Diastolic below 40")]
        [DataRow(120, 101, DisplayName = "Diastolic above 100")]
        public void Range_ValuesOutsideLimits_AreInvalid(int systolic, int diastolic)
        {
            Assert.IsFalse(IsValid(new BloodPressure { Systolic = systolic, Diastolic = diastolic }));
        }
    }

    [TestClass]
    public sealed class BloodPressureModelTests
    {
        [TestMethod]
        public void OnGet_SetsDefaultReading()
        {
            var model = new BloodPressureModel(NullLogger<BloodPressureModel>.Instance);

            model.OnGet();

            Assert.AreEqual(100, model.BP.Systolic);
            Assert.AreEqual(60, model.BP.Diastolic);
        }

        [TestMethod]
        public void OnPost_SystolicHigherThanDiastolic_IsValid()
        {
            var model = new BloodPressureModel(NullLogger<BloodPressureModel>.Instance) { BP = new BloodPressure { Systolic = 120, Diastolic = 80 } };

            var result = model.OnPost();

            Assert.IsInstanceOfType<PageResult>(result);
            Assert.IsTrue(model.ModelState.IsValid);
        }

        [TestMethod]
        [DataRow(80, 90, DisplayName = "Systolic lower than diastolic")]
        [DataRow(90, 90, DisplayName = "Systolic equal to diastolic")]
        public void OnPost_SystolicNotHigherThanDiastolic_AddsModelError(int systolic, int diastolic)
        {
            var model = new BloodPressureModel(NullLogger<BloodPressureModel>.Instance)
                { BP = new BloodPressure { Systolic = systolic, Diastolic = diastolic } };

            var result = model.OnPost();

            Assert.IsInstanceOfType<PageResult>(result);
            Assert.IsFalse(model.ModelState.IsValid);
            Assert.AreEqual(1, model.ModelState.ErrorCount);
        }
    }

    [TestClass]
    public sealed class OtherPageModelTests
    {
        private static ErrorModel CreateErrorModel(string traceId) =>
            new(NullLogger<ErrorModel>.Instance)
            {
                PageContext = new PageContext { HttpContext = new DefaultHttpContext { TraceIdentifier = traceId } }
            };

        [TestMethod]
        public void ErrorOnGet_NoActivity_UsesTraceIdentifier()
        {
            Activity.Current = null;
            var model = CreateErrorModel("trace-123");

            model.OnGet();

            Assert.AreEqual("trace-123", model.RequestId);
            Assert.IsTrue(model.ShowRequestId);
        }

        [TestMethod]
        public void ErrorOnGet_WithActivity_UsesActivityId()
        {
            using var activity = new Activity("test").Start();
            var model = CreateErrorModel("trace-123");

            model.OnGet();

            Assert.AreEqual(activity.Id, model.RequestId);
        }

        [TestMethod]
        public void Error_ShowRequestId_FalseWhenEmpty()
        {
            var model = CreateErrorModel("x");
            Assert.IsFalse(model.ShowRequestId);
        }

        [TestMethod]
        public void PrivacyOnGet_DoesNotThrow()
        {
            var model = new PrivacyModel(NullLogger<PrivacyModel>.Instance);
            model.OnGet();
            Assert.IsNotNull(model);
        }
    }
    
      
    [TestMethod]
    [DataRow(80, 50, "Your blood pressure is low. If you feel dizzy or faint, speak to your GP.")]
    [DataRow(110, 70, "Your blood pressure is ideal. Keep up a healthy lifestyle.")]
    [DataRow(130, 70, "Your blood pressure is slightly raised. Consider reducing salt, exercising regularly and rechecking soon.")]
    [DataRow(150, 95, "Your blood pressure is high. Please contact your GP or a healthcare professional.")]
    public void Advice_ReturnsAdviceForCategory(int systolic, int diastolic, string expected)
    {
        var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };

        Assert.AreEqual(expected, bp.Advice);
    }

    [TestMethod]
    public void Advice_EveryCategoryHasAdvice()
    {
        foreach (var category in Enum.GetValues<BPCategory>())
        {
            Assert.IsTrue(BloodPressure.HasAdviceFor(category), $"No advice defined for {category}");
        }
    }
}