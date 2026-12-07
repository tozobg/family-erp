using FERP.Core.DTOs.Output;
using FERP.Models.Enums;

namespace FERP.ViewModels.Transactions
{
    public class TransactionIndexViewModel
    {
        public PagedResultDto<TransactionListItemDto> Transactions { get; set; } = new();

        public string? SearchTerm { get; set; }

        public TransactionType? Type { get; set; }
    }
}