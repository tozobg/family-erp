using FERP.Data.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    public class FinancialAccount
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(FamilyMember))]
        public Guid FamilyMemberId { get; set; }

        [Required]
        [MaxLength(EntityValidation.FinancialAccount.NameMaxLength)]
        public string Name { get; set; } = "Personal Account";

        [MaxLength(EntityValidation.FinancialAccount.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties

        public virtual FamilyMember FamilyMember { get; set; } = null!;

        public virtual ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();

        [InverseProperty(nameof(Transfer.FromAccount))]
        public virtual ICollection<Transfer> TransfersSent { get; set; }
            = new List<Transfer>();

        [InverseProperty(nameof(Transfer.ToAccount))]
        public virtual ICollection<Transfer> TransfersReceived { get; set; }
            = new List<Transfer>();
    }
}
