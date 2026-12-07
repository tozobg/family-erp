using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IFamilyRepository Families { get; }
        IFamilyMemberRepository FamilyMembers { get; }
        IRepository<FamilySettings> FamilySettings { get; }
        IFinancialAccountRepository FinancialAccounts { get; }
        IRepository<Category> Categories { get; }
        IRepository<Transaction> Transactions { get; }
        IRepository<Transfer> Transfers { get; }
        IRepository<RecurringTransaction> RecurringTransactions { get; }
        IRepository<RecurringTransactionSkip> RecurringTransactionSkips { get; }

        Task<int> CompleteAsync();
    }
}