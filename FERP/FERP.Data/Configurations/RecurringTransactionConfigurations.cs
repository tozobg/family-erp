
using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class RecurringTransactionConfigurations : IEntityTypeConfiguration<RecurringTransaction>
    {
        public void Configure(EntityTypeBuilder<RecurringTransaction> entity)
        {
            entity
                .HasOne(rt => rt.FinancialAccount)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(rt => rt.Category)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(rt => rt.CreatedByFamilyMember)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
