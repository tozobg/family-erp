using FERP.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    [Index(nameof(FamilyId), nameof(UserId), IsUnique = true)]
    public class FamilyMember
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(Family))]
        public Guid FamilyId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }

        public FamilyMemberType? MemberType { get; set; }

        [Required]
        public FamilyMemberStatus Status { get; set; }
            = FamilyMemberStatus.Pending;

        [Required]
        public bool IsFamilyAdmin { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties

        public virtual ApplicationUser User { get; set; } = null!;

        public virtual Family Family { get; set; } = null!;

        public virtual ICollection<FinancialAccount> FinancialAccounts { get; set; }
            = new List<FinancialAccount>();

        public virtual ICollection<Transaction> TransactionsPerformed { get; set; }
            = new List<Transaction>();

        public virtual ICollection<Transfer> TransfersPerformed { get; set; }
            = new List<Transfer>();
    }
}
