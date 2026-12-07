using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IFamilyService
    {
        Task<Family> CreateFamilyAsync(
            Guid userId,
            CreateFamilyDto inputModel);

        Task<IEnumerable<FamilyListItemDto>> GetUserFamiliesAsync(Guid userId);

        Task<bool> IsUserActiveMemberAsync(Guid userId, Guid familyId);

        Task<bool> IsFamilyAdminAsync(Guid userId, Guid familyId);
    }
}