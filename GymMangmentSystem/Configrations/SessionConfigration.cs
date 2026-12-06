using GymMangmentSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configrations
{
    public class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityConstraint", "Capacity between 1 AND 25");
                t.HasCheckConstraint("Session_StartEndCheck", "EndDate > StartDate");
            });

            builder.HasOne(s => s.Trainer)
                   .WithMany(x => x.Sessions)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}