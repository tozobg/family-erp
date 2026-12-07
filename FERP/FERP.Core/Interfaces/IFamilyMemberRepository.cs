
using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IFamilyMemberRepository : IRepository<FamilyMember>
    {
        Task<FamilyMember?> GetByUserAndFamilyAsync(
            Guid userId, Guid familyId);
    }
}
