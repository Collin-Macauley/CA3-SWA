using System.ComponentModel.DataAnnotations;

namespace NeoTracker.Client.Models
{
    // search dates, max 7 days
    public class DateRange : IValidatableObject
    {
        public const int MaxDays = 7;

        [Required(ErrorMessage = "Please choose a start date.")]
        public DateOnly? Start { get; set; }

        [Required(ErrorMessage = "Please choose an end date.")]
        public DateOnly? End { get; set; }

        // check the dates
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Start == null || End == null)
            {
                yield break;
            }

            int days = End.Value.DayNumber - Start.Value.DayNumber;

            if (days < 0)
            {
                yield return new ValidationResult("The end date must be on or after the start date.", new[] { nameof(End) });
            }
            else if (days > MaxDays)
            {
                yield return new ValidationResult($"The date range can't be more than {MaxDays} days.", new[] { nameof(End) });
            }
        }
    }
}
