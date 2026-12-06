using FERP.Core.Interfaces;
using FERP.Models;

namespace FERP.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IRepository<Family> Families { get; }
        public IRepository<FamilyMember> FamilyMembers { get; }
        public IRepository<FamilySettings> FamilySettings { get; }
        public IRepository<FinancialAccount> FinancialAccounts { get; }
        public IRepository<Category> Categories { get; }
        public IRepository<Transaction> Transactions { get; }
        public IRepository<Transfer> Transfers { get; }
        public IRepository<RecurringTransaction> RecurringTransactions { get; }
        public IRepository<RecurringTransactionSkip> RecurringTransactionSkips { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Families = new Repository<Family>(_context);
            FamilyMembers = new Repository<FamilyMember>(_context);
            FamilySettings = new Repository<FamilySettings>(_context);
            FinancialAccounts = new Repository<FinancialAccount>(_context);
            Categories = new Repository<Category>(_context);
            Transactions = new Repository<Transaction>(_context);
            Transfers = new Repository<Transfer>(_context);
            RecurringTransactions = new Repository<RecurringTransaction>(_context);
            RecurringTransactionSkips = new Repository<RecurringTransactionSkip>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}