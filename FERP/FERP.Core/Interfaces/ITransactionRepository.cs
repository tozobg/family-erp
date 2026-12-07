using FERP.Core.DTOs.Output;
using FERP.Models;
using FERP.Models.Enums;

namespace FERP.Core.Interfaces
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        Task<PagedResultDto<Transaction>> GetVisibleTransactionsAsync(
            Guid familyId,
            Guid familyMemberId,
            bool isFamilyAdmin,
            FamilyMemberType? memberType,
            string? searchTerm,
            TransactionType? type,
            int page,
            int pageSize);
    }
}
