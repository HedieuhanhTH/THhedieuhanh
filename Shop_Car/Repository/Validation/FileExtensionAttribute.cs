using System.ComponentModel.DataAnnotations;

namespace Shop_Car.Repository.Validation
{
    public class FileExtensionAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                var extension = Path.GetExtension(file.FileName);
                string[] extensions = { "jpg", "png", "jpeg", "jpe", "jif", "jfif", "jfi", "gif", "bmp", "tiff", "tif", "webp", "svg", "psd" };
                bool result = extension.Any(x => extension.EndsWith(x));
                if (!result)
                {
                    return new ValidationResult("Định dạng ảnh không cho phép");
                }
            }
            return ValidationResult.Success;
        }
    }
}
