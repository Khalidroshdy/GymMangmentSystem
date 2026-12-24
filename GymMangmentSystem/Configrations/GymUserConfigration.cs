using GymMangmentSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name).HasColumnType("VarChar").HasMaxLength(50);
        builder.Property(x => x.Email).HasColumnType("VarChar").HasMaxLength(100);
        builder.Property(x => x.Phone).HasColumnType("VarChar").HasMaxLength(11);

        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint($"{typeof(T).Name}_EmailCheck", "Email LIKE '%@%'");
            t.HasCheckConstraint($"{typeof(T).Name}_PhoneCheck",
                "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
        });
    }
}