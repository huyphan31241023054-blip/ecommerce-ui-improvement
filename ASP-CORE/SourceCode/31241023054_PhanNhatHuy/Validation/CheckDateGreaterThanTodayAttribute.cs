using System.ComponentModel.DataAnnotations;

namespace _31241023054_PhanNhatHuy.Validation;

public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        // A date input has no time component. Compare calendar dates consistently.
        if (value is DateTime date && date.Date >= DateTime.Today)
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage ?? "Ngày phát hành phải từ hôm nay trở đi.");
    }
}
