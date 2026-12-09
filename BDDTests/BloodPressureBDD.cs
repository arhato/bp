using System.ComponentModel.DataAnnotations;
using BPCalculator;
using BPCalculator.Pages;
using Microsoft.Extensions.Logging.Abstractions;
using Reqnroll;

namespace BDDTests;

[Binding]
public sealed class BloodPressureBDD
{
    private readonly BloodPressure _reading = new();
    private BPCategory _category;
    private readonly List<string> _errors = new();

    [Given("a systolic reading of {int}")]
    public void GivenASystolicReadingOf(int systolic) => _reading.Systolic = systolic;

    [Given("a diastolic reading of {int}")]
    public void GivenADiastolicReadingOf(int diastolic) => _reading.Diastolic = diastolic;

    [When("the reading is categorised")]
    public void WhenTheReadingIsCategorised() => _category = _reading.Category;

    [When("the reading is validated")]
    public void WhenTheReadingIsValidated()
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(_reading, new ValidationContext(_reading), results, validateAllProperties: true);
        _errors.AddRange(results.Select(r => r.ErrorMessage ?? string.Empty));
    }

    [When("the reading is submitted")]
    public void WhenTheReadingIsSubmitted()
    {
        var model = new BloodPressureModel(NullLogger<BloodPressureModel>.Instance) { BP = _reading };
        model.OnPost();
        _errors.AddRange(model.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage));
    }

    [Then("the category should be {string}")]
    public void ThenTheCategoryShouldBe(string expected) =>
        Assert.AreEqual(Enum.Parse<BPCategory>(expected), _category);

    [Then("the reading should be rejected with the message {string}")]
    public void ThenTheReadingShouldBeRejectedWithTheMessage(string message) =>
        Assert.Contains(message, _errors);

    [Then("the reading should be accepted")]
    public void ThenTheReadingShouldBeAccepted() =>
        Assert.AreEqual(0, _errors.Count, string.Join(", ", _errors));
    
    [Then("the advice should be {string}")]
    public void ThenTheAdviceShouldBe(string expected) =>
        Assert.AreEqual(expected, _reading.Advice);
}