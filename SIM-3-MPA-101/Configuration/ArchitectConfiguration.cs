using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIM_3_MPA_101.Models;

namespace SIM_3_MPA_101.Configuration
{
    public class ArchitectConfiguration : IEntityTypeConfiguration<Architect>
    {
        public void Configure(EntityTypeBuilder<Architect> builder)
        {
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(512);
            builder.Property(x => x.ImagePath).IsRequired();

            builder.HasOne(x => x.Position).WithMany(x => x.Architects).HasForeignKey(x => x.PositionId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
