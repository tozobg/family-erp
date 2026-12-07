
using FERP.Models.Enums;

namespace FERP.Core.DTOs.Output
{
    public class TransactionListItemDto
    {
        public Guid Id { get; set; }

        public string AccountName { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public string PerformedByName { get; set; } = null!;

        public TransactionType Type { get; set; }

        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public DateTime TransactionDate { get; set; }
    }
}
