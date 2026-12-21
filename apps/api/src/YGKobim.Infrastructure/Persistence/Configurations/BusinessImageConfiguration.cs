using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YGKobim.Domain.Businesses;

namespace YGKobim.Infrastructure.Persistence.Configurations;

internal sealed class BusinessImageConfiguration : IEntityTypeConfiguration<BusinessImage>
{
    public void Configure(EntityTypeBuilder<BusinessImage> builder)
    {
        builder.ToTable("business_images");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();

        builder.Property(i => i.StorageKey)
            .HasMaxLength(BusinessImageConstraints.StorageKeyMaxLength)
            .IsRequired();

        builder.HasIndex(i => new { i.BusinessId, i.SortOrder });
    }
}
