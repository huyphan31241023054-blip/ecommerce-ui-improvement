using System.ComponentModel.DataAnnotations;
using _31241023054_PhanNhatHuy.Data;

namespace _31241023054_PhanNhatHuy.Validation;

public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null || !int.TryParse(value.ToString(), out int genreId))
            return new ValidationResult("Thể loại phải là ID hợp lệ.");

        var context = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext));
        return context.Genres.Any(genre => genre.ID == genreId)
            ? ValidationResult.Success
            : new ValidationResult("Thể loại không tồn tại.");
    }
}
