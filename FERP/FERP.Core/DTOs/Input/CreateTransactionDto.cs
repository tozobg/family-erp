using FERP.Data.Common;
using FERP.Data.Common.Messages;
using FERP.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FERP.Core.DTOs.Input
{
    public class CreateTransactionDto
    {
        [Required]
        public Guid FinancialAccountId { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        [Range(
            typeof(decimal),
            EntityValidation.Transaction.MinimumAmount,
            EntityValidation.Transaction.MaximumAmount,
            ErrorMessage = ValidationMessages.InvalidAmount)]
        public decimal Amount { get; set; }

        [MaxLength(EntityValidation.Transaction.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.Today;
    }
}
