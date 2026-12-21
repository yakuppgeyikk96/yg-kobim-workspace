using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YGKobim.Domain.Locations;
using YGKobim.Infrastructure.Persistence.Seed;

namespace YGKobim.Infrastructure.Persistence.Configurations;

internal sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name)
            .HasMaxLength(LocationConstraints.NameMaxLength)
            .IsRequired();

        builder.Property(c => c.Slug)
            .HasMaxLength(LocationConstraints.SlugMaxLength)
            .IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();

        builder.HasData(CitySeed.Data);
    }
}
