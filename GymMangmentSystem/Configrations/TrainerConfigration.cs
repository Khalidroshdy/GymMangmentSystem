using GymMangmentSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configrations;

public class TrainerConfigration : GymUserConfigration<Trainer>, IEntityTypeConfiguration<Trainer>

{
    public void configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(x => x.CreatedAt).HasDefaultValue("GetDate").HasColumnName("HireDate");
        base.Configure(builder);

    }
}

