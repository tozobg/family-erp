using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class RecurringTransactionSkipConfigurations : IEntityTypeConfiguration<RecurringTransactionSkip>
    {
        public void Configure(EntityTypeBuilder<RecurringTransactionSkip> entity)
        {
            entity
                .HasOne(rs => rs.RecurringTransaction)
                .WithMany(rt => rt.SkippedOccurrences)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}