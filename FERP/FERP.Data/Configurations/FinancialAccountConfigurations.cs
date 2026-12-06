using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class FinancialAccountConfigurations : IEntityTypeConfiguration<FinancialAccount>
    {
        public void Configure(EntityTypeBuilder<FinancialAccount> entity)
        {
            entity
                .HasOne(a => a.FamilyMember)
                .WithMany(fm => fm.FinancialAccounts)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}