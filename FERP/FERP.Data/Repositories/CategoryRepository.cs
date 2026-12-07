using FERP.Core.Interfaces;
using FERP.Models;
using FERP.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FERP.Data.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetByFamilyIdAsync(Guid familyId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.FamilyId == familyId)
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAndFamilyIdAsync(Guid categoryId, Guid familyId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == categoryId &&
                    c.FamilyId == familyId);
        }

        public async Task<bool> ExistsByNameAndTypeAsync(
            Guid familyId,
            string name,
            TransactionType type)
        {
            return await _context.Categories
                .AnyAsync(c =>
                    c.FamilyId == familyId &&
                    c.Name.ToLower() == name.ToLower() &&
                    c.Type == type);
        }
    }
}