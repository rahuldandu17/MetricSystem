using System.ComponentModel.DataAnnotations;

namespace MetricSystem.Models
{
    public class TemperatureModel
    {
        [Display(Name = "Fahrenheit Value")]
        public double? FahrenheitValue { get; set; }

        [Display(Name = "Celsius Value")] 
        public double? CelsiusValue { get; set; }

        public double ConvertToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        public double ConvertToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
    }
}
