
using FERP.Data.Common;
using FERP.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    public class RecurringTransaction
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(FinancialAccount))]
        public Guid FinancialAccountId { get; set; }

        [Required]
        [ForeignKey(nameof(Category))]
        public Guid CategoryId { get; set; }

        [Required]
        [ForeignKey(nameof(CreatedByFamilyMember))]
        public Guid CreatedByFamilyMemberId { get; set; }

        [Required]
        [MaxLength(EntityValidation.RecurringTransaction.NameMaxLength)]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.RecurringTransaction.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public RecurrenceType RecurrenceType { get; set; }

        [Required]
        [Range(1, 365)]
        public int Interval { get; set; } = 1;

        [Range(1, 31)]
        public int? DayOfMonth { get; set; }

        [Required]
        public DateTime NextOccurrenceDate { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsActive { get; set; } = true;


        // Navigation properties

        public virtual FinancialAccount FinancialAccount { get; set; } = null!;

        public virtual Category Category { get; set; } = null!;

        public virtual FamilyMember CreatedByFamilyMember { get; set; } = null!;

        public virtual ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();

        public virtual ICollection<RecurringTransactionSkip> SkippedOccurrences { get; set; } = new List<RecurringTransactionSkip>();
    }
}
