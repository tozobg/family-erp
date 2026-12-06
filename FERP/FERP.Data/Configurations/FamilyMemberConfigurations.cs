using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class FamilyMemberConfigurations : IEntityTypeConfiguration<FamilyMember>
    {
        public void Configure(EntityTypeBuilder<FamilyMember> entity)
        {
            entity
                .HasOne(fm => fm.User)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}