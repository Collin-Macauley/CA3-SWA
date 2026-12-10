using System.ComponentModel.DataAnnotations;

namespace NeoTracker.Client.Models
{
    // Date range for the Close Approaches search. NeoWs accepts at most 7 days.
    public class DateRange : IValidatableObject
    {
        public const int MaxDays = 7;

        [Required(ErrorMessage = "Please choose a start date.")]
        public DateOnly? Start { get; set; }

        [Required(ErrorMessage = "Please choose an end date.")]
        public DateOnly? End { get; set; }

        // rules that compare the two dates
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Start == null || End == null)
            {
                yield break;                                // [Required] already reports missing dates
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
