using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

// page model

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        private readonly ILogger<BloodPressureModel> _logger;

        public BloodPressureModel(ILogger<BloodPressureModel> logger)
        {
            _logger = logger;
        } 
        
        [BindProperty]                              // bound on POST
        public BloodPressure BP { get; set; }
        
        // setup initial data
        public void OnGet()
        {
            BP = new BloodPressure() { Systolic = 100, Diastolic = 60 };
        }

        // POST, validate
        public IActionResult OnPost()
        {
            // extra validation
            if (!(BP.Systolic > BP.Diastolic))
            {
                ModelState.AddModelError("", "Systolic must be greater than Diastolic");
                _logger.LogWarning("Invalid values:systolic {Systolic} not greater than diastolic {Diastolic}",
                    BP.Systolic, BP.Diastolic);
            }
            else if (ModelState.IsValid)
            {
                _logger.LogInformation("BP calculated: {Category} for {Systolic}/{Diastolic}", BP.Category, BP.Systolic, BP.Diastolic);
            }
            return Page();
        }
    }
}