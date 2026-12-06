
using FERP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FERP.Data.Configurations
{
    public class TransferConfigurations : IEntityTypeConfiguration<Transfer>
    {
        public void Configure(EntityTypeBuilder<Transfer> entity)
        {
            entity
                .HasOne(t => t.FromAccount)
                .WithMany(a => a.TransfersSent)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(t => t.ToAccount)
                .WithMany(a => a.TransfersReceived)
                .OnDelete(DeleteBehavior.NoAction);

            entity
                .HasOne(t => t.PerformedByFamilyMember)
                .WithMany(fm => fm.TransfersPerformed)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
