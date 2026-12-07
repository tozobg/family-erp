
using System.ComponentModel.DataAnnotations;
using FERP.Data.Common;

namespace FERP.Core.DTOs.Input
{
    public class CreateFinancialAccountDto
    {
        [Required(ErrorMessage = "Account name is required.")]
        [MinLength(3, ErrorMessage = "Account name must be at least 3 characters long.")]
        [MaxLength(EntityValidation.FinancialAccount.NameMaxLength,
            ErrorMessage = "Account name cannot exceed the maximum allowed length.")]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.FinancialAccount.DescriptionMaxLength,
            ErrorMessage = "Description cannot exceed the maximum allowed length.")]
        public string? Description { get; set; }
    }
}
