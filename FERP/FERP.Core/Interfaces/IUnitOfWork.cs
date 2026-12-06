using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Family> Families { get; }
        IRepository<FamilyMember> FamilyMembers { get; }
        IRepository<FamilySettings> FamilySettings { get; }
        IRepository<FinancialAccount> FinancialAccounts { get; }
        IRepository<Category> Categories { get; }
        IRepository<Transaction> Transactions { get; }
        IRepository<Transfer> Transfers { get; }
        IRepository<RecurringTransaction> RecurringTransactions { get; }
        IRepository<RecurringTransactionSkip> RecurringTransactionSkips { get; }

        Task<int> CompleteAsync();
    }
}