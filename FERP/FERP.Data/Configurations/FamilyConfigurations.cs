using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class FamilyConfigurations : IEntityTypeConfiguration<Family>
    {
        public void Configure(EntityTypeBuilder<Family> entity)
        {
            entity
                .HasMany(f => f.FamilyMembers)
                .WithOne(fm => fm.Family)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasMany(f => f.Categories)
                .WithOne(c => c.Family)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(f => f.FamilySettings)
                .WithOne(fs => fs.Family)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}