
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;

namespace FERP.Core.Interfaces
{
    public interface IFinancialAccountService
    {
        Task<IEnumerable<FinancialAccountListItemDto>> GetFamilyAccountsAsync(
            Guid userId, Guid familyId);

        Task CreateAccountAsync(Guid userId, Guid familyId,
            CreateFinancialAccountDto inputModel);
    }
}
