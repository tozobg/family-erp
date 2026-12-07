using FERP.Core.Interfaces;
using FERP.Models;
using Microsoft.EntityFrameworkCore;

namespace FERP.Data.Repositories
{
    public class FamilyMemberRepository
        : Repository<FamilyMember>, IFamilyMemberRepository
    {
        private readonly ApplicationDbContext _context;

        public FamilyMemberRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<FamilyMember?> GetByUserAndFamilyAsync(
            Guid userId, Guid familyId)
        {
            return await _context.FamilyMembers
                .Include(member => member.User)
                .FirstOrDefaultAsync(member =>
                    member.UserId == userId &&
                    member.FamilyId == familyId &&
                    member.IsActive &&
                    member.Status == FERP.Models.Enums.FamilyMemberStatus.Active);
        }
    }
}
