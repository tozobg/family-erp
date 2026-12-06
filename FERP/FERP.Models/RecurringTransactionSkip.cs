
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FERP.Models
{
    [Index(nameof(RecurringTransactionId), nameof(OccurrenceDate), IsUnique = true)]
    public class RecurringTransactionSkip
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(RecurringTransaction))]
        public Guid RecurringTransactionId { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime OccurrenceDate { get; set; }

        public virtual RecurringTransaction RecurringTransaction { get; set; } = null!;
    }
}
