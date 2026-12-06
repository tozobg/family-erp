using FERP.Core.Interfaces;
using FERP.Models;
using FERP.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FERP.Data.Repositories
{
    public class FamilyRepository : Repository<Family>, IFamilyRepository
    {
        private readonly ApplicationDbContext _context;

        public FamilyRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Family>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Families
                .AsNoTracking()
                .Where(f => f.FamilyMembers.Any(fm =>
                    fm.UserId == userId &&
                    fm.IsActive &&
                    fm.Status == FamilyMemberStatus.Active))
                .ToListAsync();
        }
    }
}