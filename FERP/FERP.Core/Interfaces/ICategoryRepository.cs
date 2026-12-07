using FERP.Models;
using FERP.Models.Enums;

namespace FERP.Core.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetByFamilyIdAsync(Guid familyId);

        Task<Category?> GetByIdAndFamilyIdAsync(Guid categoryId, Guid familyId);

        Task<bool> ExistsByNameAndTypeAsync(
            Guid familyId,
            string name,
            TransactionType type);
    }
}