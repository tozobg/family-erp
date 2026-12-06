using System.ComponentModel.DataAnnotations;

namespace FERP.Core.Utilities
{
    public static class DtoValidator
    {
        public static void Validate(object dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            ValidationContext validationContext = new(dto);

            List<ValidationResult> validationResults = new();

            bool isValid = Validator.TryValidateObject(
                dto,
                validationContext,
                validationResults,
                validateAllProperties: true);

            if (!isValid)
            {
                string errorMessage = string.Join(
                    Environment.NewLine,
                    validationResults.Select(result => result.ErrorMessage));

                throw new ValidationException(errorMessage);
            }
        }
    }
}