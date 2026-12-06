using FERP.Data.Common;
using FERP.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(FinancialAccount))]
        public Guid FinancialAccountId { get; set; }

        [Required]
        [ForeignKey(nameof(PerformedByFamilyMember))]
        public Guid PerformedByFamilyMemberId { get; set; }

        [Required]
        [ForeignKey(nameof(Category))]
        public Guid CategoryId { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [ForeignKey(nameof(RecurringTransaction))]
        public Guid? RecurringTransactionId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(EntityValidation.Transaction.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        // Navigation properties

        public virtual FinancialAccount FinancialAccount { get; set; } = null!;

        public virtual FamilyMember PerformedByFamilyMember { get; set; } = null!;

        public virtual Category Category { get; set; } = null!;

        public virtual RecurringTransaction? RecurringTransaction { get; set; }
    }
}