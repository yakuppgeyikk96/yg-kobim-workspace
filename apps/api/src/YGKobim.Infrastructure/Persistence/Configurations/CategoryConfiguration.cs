using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YGKobim.Domain.Categories;
using YGKobim.Infrastructure.Persistence.Seed;

namespace YGKobim.Infrastructure.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(CategoryConstraints.NameMaxLength)
            .IsRequired();

        builder.Property(c => c.Slug)
            .HasMaxLength(CategoryConstraints.SlugMaxLength)
            .IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();

        builder.HasOne(c => c.Parent)
            .WithMany()
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(CategorySeed.Data);
    }
}
