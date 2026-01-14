using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sim3.Models;

namespace Sim3.Configuration
{
    public class ArchitectConfiguration : IEntityTypeConfiguration<Architect>
    {
        public void Configure(EntityTypeBuilder<Architect> builder)
        {
            builder.Property(a=>a.FullName).IsRequired().HasMaxLength(100);
            builder.Property(a=>a.Description).IsRequired().HasMaxLength(255);
            builder.Property(a => a.SocialMedia).IsRequired();
            builder.HasOne(a=>a.Position).WithMany(p=>p.Architects).HasForeignKey(a=>a.PositionId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
