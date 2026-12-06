
using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class TransactionConfigurations : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> entity)
        {
            entity
                .HasOne(t => t.FinancialAccount)
                .WithMany(a => a.Transactions)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(t => t.PerformedByFamilyMember)
                .WithMany(fm => fm.TransactionsPerformed)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(t => t.RecurringTransaction)
                .WithMany(rt => rt.Transactions)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasIndex(t => new { t.RecurringTransactionId, t.TransactionDate })
                .IsUnique()
                .HasFilter("[RecurringTransactionId] IS NOT NULL");
        }
    }
}
