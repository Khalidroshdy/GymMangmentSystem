using GymMangmentSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;

public class GymUserConfigration <T>: IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name).HasColumnType("VarChar").HasMaxLength(50);
        builder.Property(x => x.Phone).HasColumnType("VarChar").HasMaxLength(11);

        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();
        builder.ToTable(T =>
        {
            T.HasCheckConstraint("Email_ Format Checked", "Email like '%@%'");
            T.HasCheckConstraint("Phone_FormatChecked", "Len(Phone)=11 And (Phone like '010%' or Phone like '011%')");
        });
    }
}

