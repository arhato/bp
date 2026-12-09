using Microsoft.Playwright;

namespace E2ETests;

[TestClass]
[TestCategory("E2E")]
public class BloodPressureE2E : PageTest
{
    private static readonly string BaseUrl =
        Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5000";

    private async Task SubmitReadingAsync(int systolic, int diastolic)
    {
        await Page.GotoAsync(BaseUrl);
        await Page.GetByLabel("Systolic", new() { Exact = true }).FillAsync(systolic.ToString());
        await Page.GetByLabel("Diastolic", new() { Exact = true }).FillAsync(diastolic.ToString());
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
    }

    [TestMethod]
    public async Task HomePage_Loads()
    {
        await Page.GotoAsync(BaseUrl);
        await Expect(Page).ToHaveTitleAsync(new Regex("BP Category Calculator"));
    }

    [TestMethod]
    [DataRow(80, 50, "Low Blood Pressure")]
    [DataRow(110, 70, "Ideal Blood Pressure")]
    [DataRow(130, 70, "Pre-High Blood Pressure")]
    [DataRow(150, 95, "High Blood Pressure")]
    public async Task ValidReading_ShowsCategory(int systolic, int diastolic, string expected)
    {
        await SubmitReadingAsync(systolic, diastolic);
        await Expect(Page.GetByText(expected, new() { Exact = true })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task SystolicOutOfRange_ShowsValidationError()
    {
        await SubmitReadingAsync(200, 80);
        await Expect(Page.GetByText("Invalid Systolic Value")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task SystolicNotHigherThanDiastolic_ShowsError()
    {
        await SubmitReadingAsync(90, 95);
        await Expect(Page.GetByText("Systolic must be greater than Diastolic")).ToBeVisibleAsync();
    }
    
    [TestMethod]
    public async Task HighReading_ShowsAdvice()
    {
        await SubmitReadingAsync(150, 95);
        await Expect(Page.GetByText("Please contact your GP or a healthcare professional.")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task InvalidReading_ShowsNoAdvice()
    {
        await SubmitReadingAsync(90, 95);
        await Expect(Page.GetByText("Your blood pressure is")).ToHaveCountAsync(0);
    }
}