using Microsoft.AspNetCore.Mvc;
using MetricSystem.Models;

namespace MetricSystem.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new TemperatureModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(TemperatureModel model)
        {
            // Check if at least one field has a value
            bool hasFahrenheit = model.FahrenheitValue.HasValue;
            bool hasCelsius = model.CelsiusValue.HasValue;

            if (!hasFahrenheit && !hasCelsius)
            {
                ModelState.AddModelError("", "Please enter either a Fahrenheit or Celsius value");
                return View(model);
            }

            if (hasFahrenheit && hasCelsius)
            {
                ModelState.AddModelError("", "Please enter only ONE temperature value, not both");
                return View(model);
            }

            if (hasFahrenheit && model.FahrenheitValue.HasValue)
            {
                // Convert Fahrenheit to Celsius
                model.CelsiusValue = model.ConvertToCelsius(model.FahrenheitValue.Value);
            }
            else if (hasCelsius && model.CelsiusValue.HasValue)
            {
                // Convert Celsius to Fahrenheit
                model.FahrenheitValue = model.ConvertToFahrenheit(model.CelsiusValue.Value);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Clear()
        {
            return RedirectToAction("Index");
        }
    }
}
