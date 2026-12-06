using FERP.Data.Common;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    [Index(nameof(FamilyId), IsUnique = true)]
    public class FamilySettings
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(Family))]
        public Guid FamilyId { get; set; }

        [Required]
        [MaxLength(EntityValidation.FamilySettings.CurrencyCodeMaxLength)]
        public string CurrencyCode { get; set; } = "EUR";

        // Navigation properties

        public virtual Family Family { get; set; } = null!;
    }
}
