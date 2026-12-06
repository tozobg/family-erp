using FERP.Data.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    public class Transfer
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(FromAccount))]
        public Guid FromAccountId { get; set; }

        [Required]
        [ForeignKey(nameof(ToAccount))]
        public Guid ToAccountId { get; set; }

        [Required]
        [ForeignKey(nameof(PerformedByFamilyMember))]
        public Guid PerformedByFamilyMemberId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(EntityValidation.Transfer.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public DateTime TransferDate { get; set; }

        // Navigation properties

        public virtual FinancialAccount FromAccount { get; set; } = null!;

        public virtual FinancialAccount ToAccount { get; set; } = null!;

        public virtual FamilyMember PerformedByFamilyMember { get; set; } = null!;
    }
}