using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IFamilyRepository : IRepository<Family>
    {
        Task<IEnumerable<Family>> GetByUserIdAsync(Guid userId);
    }
}