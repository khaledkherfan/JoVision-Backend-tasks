using Microsoft.AspNetCore.Mvc;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BirthDateFormController : ControllerBase
    {
        [HttpPost]
        public IActionResult GetAge(
            [FromForm] string? name,
            [FromForm] int? years,
            [FromForm] int? months,
            [FromForm] int? days)
        {
            string personName = GetName(name);

            if (!years.HasValue || !months.HasValue || !days.HasValue)
            {
                return Content(
                    $"Hello {personName}, I can't calculate your age without knowing your birthdate!"
                );
            }

            if (!IsValidBirthDate(years.Value, months.Value, days.Value))
            {
                return BadRequest("Invalid birthdate.");
            }

            DateTime birthDate = new DateTime(
                years.Value,
                months.Value,
                days.Value
            );

            if (birthDate > DateTime.Today)
            {
                return BadRequest("Birthdate cannot be in the future.");
            }

            int age = CalculateAge(birthDate);

            return Content($"Hello {personName}, your age is {age}");
        }

        private string GetName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "anonymous";
            }
            return name;
        }

        private bool IsValidBirthDate(int year, int month, int day)
        {
            try
            {
                DateTime birthDate = new DateTime(year, month, day);
                return true;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        private int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }
    }
}