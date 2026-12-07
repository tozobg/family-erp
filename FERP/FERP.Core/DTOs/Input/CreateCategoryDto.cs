
using System.ComponentModel.DataAnnotations;
using FERP.Data.Common;
using FERP.Data.Common.Messages;
using FERP.Models.Enums;

namespace FERP.Core.DTOs.Input
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = ValidationMessages.CategoryNameRequired)]
        [MinLength(2, ErrorMessage = "Category name must be at least 2 characters long.")]
        [MaxLength(EntityValidation.Category.NameMaxLength,
            ErrorMessage = "Category name cannot exceed the maximum allowed length.")]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.Category.DescriptionMaxLength,
            ErrorMessage = "Description cannot exceed the maximum allowed length.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = ValidationMessages.InvalidCategoryType)]
        public TransactionType Type { get; set; }
    }
}
