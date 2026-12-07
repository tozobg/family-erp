using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IFamilyRepository Families { get; }
        IFamilyMemberRepository FamilyMembers { get; }
        IFinancialAccountRepository FinancialAccounts { get; }
        ICategoryRepository Categories { get; }
        ITransactionRepository Transactions { get; }
        IRepository<FamilySettings> FamilySettings { get; }
        IRepository<Transfer> Transfers { get; }
        IRepository<RecurringTransaction> RecurringTransactions { get; }
        IRepository<RecurringTransactionSkip> RecurringTransactionSkips { get; }

        Task<int> CompleteAsync();
    }
}