
using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IFinancialAccountRepository : IRepository<FinancialAccount>
    {
        Task<IEnumerable<FinancialAccount>> GetByFamilyIdAsync(Guid familyId);

        Task<FinancialAccount?> GetByIdAndFamilyIdAsync(Guid accountId, Guid familyId);
    }
}
