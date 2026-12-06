using FERP.Data.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FERP.Models
{
    [Index(nameof(JoinCode), IsUnique = true)]
    public class Family
    {

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(EntityValidation.Family.NameMaxLength)]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.Family.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(EntityValidation.Family.JoinCodeMaxLength)]
        public string JoinCode { get; set; } = null!;

        // Navigation properties

        public virtual ICollection<FamilyMember> FamilyMembers { get; set; }
            = new List<FamilyMember>();
        
        public virtual ICollection<Category> Categories { get; set; }
            = new List<Category>();

        public virtual FamilySettings? FamilySettings { get; set; }
    }
}
