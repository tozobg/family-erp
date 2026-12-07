
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Models.Enums;

namespace FERP.Core.Interfaces
{
    public interface ITransactionService
    {
        Task<TransactionListItemDto> CreateTransactionAsync(
            Guid userId, Guid familyId, CreateTransactionDto inputModel);

        Task<PagedResultDto<TransactionListItemDto>> GetFamilyTransactionsAsync(
            Guid userId,
            Guid familyId,
            string? searchTerm,
            TransactionType? type,
            int page,
            int pageSize);
    }
}
