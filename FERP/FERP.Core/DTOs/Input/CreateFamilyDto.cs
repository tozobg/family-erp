using System.ComponentModel.DataAnnotations;
using FERP.Data.Common;

namespace FERP.Core.DTOs.Input
{
    public class CreateFamilyDto
    {
        [Required(ErrorMessage = "Family name is required.")]
        [MinLength(3, ErrorMessage = "Family name must be at least 3 characters long.")]
        [MaxLength(EntityValidation.Family.NameMaxLength,
            ErrorMessage = "Family name cannot exceed the maximum allowed length.")]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.Family.DescriptionMaxLength,
            ErrorMessage = "Description cannot exceed the maximum allowed length.")]
        public string? Description { get; set; }
    }
}
