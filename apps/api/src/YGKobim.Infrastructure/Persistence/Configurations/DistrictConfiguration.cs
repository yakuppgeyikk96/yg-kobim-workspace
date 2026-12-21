using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YGKobim.Domain.Locations;
using YGKobim.Infrastructure.Persistence.Seed;

namespace YGKobim.Infrastructure.Persistence.Configurations;

internal sealed class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.Name)
            .HasMaxLength(LocationConstraints.NameMaxLength)
            .IsRequired();

        builder.Property(d => d.Slug)
            .HasMaxLength(LocationConstraints.SlugMaxLength)
            .IsRequired();
        builder.HasIndex(d => new { d.CityId, d.Slug }).IsUnique();

        builder.HasOne(d => d.City)
            .WithMany()
            .HasForeignKey(d => d.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(DistrictSeed.Data);
    }
}
