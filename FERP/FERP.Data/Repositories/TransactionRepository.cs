
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Models;
using FERP.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FERP.Data.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<Transaction>> GetVisibleTransactionsAsync(
    Guid familyId,
    Guid familyMemberId,
    bool isFamilyAdmin,
    FamilyMemberType? memberType,
    string? searchTerm,
    TransactionType? type,
    int page,
    int pageSize)
        {
            var query = _context.Transactions
                .AsNoTracking()
                .Include(t => t.FinancialAccount)
                .Include(t => t.Category)
                .Include(t => t.PerformedByFamilyMember)
                    .ThenInclude(fm => fm.User)
                .Where(t => t.FinancialAccount.FamilyMember.FamilyId == familyId);

            if (!isFamilyAdmin)
            {
                if (memberType == FamilyMemberType.Adult)
                {
                    query = query.Where(t =>
                        t.FinancialAccount.FamilyMemberId == familyMemberId ||
                        (t.FinancialAccount.FamilyMember.MemberType == FamilyMemberType.Child &&
                         t.FinancialAccount.FamilyMember.IsActive &&
                         t.FinancialAccount.FamilyMember.Status == FamilyMemberStatus.Active));
                }
                else
                {
                    query = query.Where(t =>
                        t.FinancialAccount.FamilyMemberId == familyMemberId);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string search = searchTerm.Trim();

                query = query.Where(t =>
                    (t.Description != null && t.Description.Contains(search)) ||
                    t.Category.Name.Contains(search) ||
                    t.FinancialAccount.Name.Contains(search));
            }

            if (type.HasValue)
            {
                query = query.Where(t => t.Type == type.Value);
            }

            int totalCount = await query.CountAsync();

            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<Transaction>
            {
                Items = transactions,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
