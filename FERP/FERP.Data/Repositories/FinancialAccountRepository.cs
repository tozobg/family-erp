
using FERP.Core.Interfaces;
using FERP.Models;
using Microsoft.EntityFrameworkCore;

namespace FERP.Data.Repositories
{
    public class FinancialAccountRepository
        : Repository<FinancialAccount>, IFinancialAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public FinancialAccountRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FinancialAccount>> GetByFamilyIdAsync(Guid familyId)
        {
            return await _context.FinancialAccounts
                .AsNoTracking()
                .Where(account => account.FamilyMember.FamilyId == familyId)
                .ToListAsync();
        }

        public async Task<FinancialAccount?> GetByIdAndFamilyIdAsync(
            Guid accountId, Guid familyId)
        {
            return await _context.FinancialAccounts
                .FirstOrDefaultAsync(account =>
                    account.Id == accountId &&
                    account.FamilyMember.FamilyId == familyId);
        }
    }
}
