using FERP.Data.Common;
using FERP.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    [Index(nameof(FamilyId), nameof(Name), nameof(Type), IsUnique = true)]
    public class Category
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(Family))]
        public Guid FamilyId { get; set; }

        [Required]
        [MaxLength(EntityValidation.Category.NameMaxLength)]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.Category.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties

        public virtual Family Family { get; set; } = null!;

        public virtual ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}