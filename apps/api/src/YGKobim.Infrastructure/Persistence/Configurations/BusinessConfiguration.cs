using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YGKobim.Domain.Businesses;

namespace YGKobim.Infrastructure.Persistence.Configurations;

internal sealed class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();

        builder.Property(b => b.Name)
            .HasMaxLength(BusinessConstraints.NameMaxLength)
            .IsRequired();

        builder.Property(b => b.Slug)
            .HasMaxLength(BusinessConstraints.SlugMaxLength)
            .IsRequired();
        builder.HasIndex(b => b.Slug).IsUnique();

        builder.Property(b => b.Summary)
            .HasMaxLength(BusinessConstraints.SummaryMaxLength);

        builder.Property(b => b.Description)
            .HasMaxLength(BusinessConstraints.DescriptionMaxLength);

        builder.Property(b => b.Phone)
            .HasMaxLength(BusinessConstraints.PhoneMaxLength)
            .IsRequired();

        builder.Property(b => b.Email)
            .HasMaxLength(BusinessConstraints.EmailMaxLength);

        builder.Property(b => b.Website)
            .HasMaxLength(BusinessConstraints.WebsiteMaxLength);

        builder.Property(b => b.LogoKey)
            .HasMaxLength(BusinessConstraints.LogoKeyMaxLength);

        builder.Property(b => b.Status)
            .HasConversion<string>().HasMaxLength(20);

        builder.HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(b => b.Address, address =>
        {
            address.Property(a => a.Neighborhood)
                .HasMaxLength(BusinessAddressConstraints.NeighborhoodMaxLength).IsRequired();
            address.Property(a => a.AddressLine)
                .HasMaxLength(BusinessAddressConstraints.AddressLineMaxLength).IsRequired();
            address.Property(a => a.PostalCode)
                .HasMaxLength(BusinessAddressConstraints.PostalCodeMaxLength);

            address.HasOne(a => a.City).WithMany()
                .HasForeignKey(a => a.CityId).OnDelete(DeleteBehavior.Restrict);
            address.HasOne(a => a.District).WithMany()
                .HasForeignKey(a => a.DistrictId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Navigation(b => b.Address).IsRequired();

        builder.OwnsOne(b => b.LegalInfo, legal =>
        {
            legal.ToTable("business_legal_infos");
            legal.WithOwner().HasForeignKey("BusinessId");
            legal.Property<Guid>("BusinessId").HasColumnName("business_id");
            legal.Property(l => l.LegalName)
                .HasMaxLength(BusinessLegalInfoConstraints.LegalNameMaxLength)
                .IsRequired();
            legal.Property(l => l.TaxNumber)
                .HasMaxLength(BusinessLegalInfoConstraints.TaxNumberMaxLength)
                .IsRequired();
            legal.Property(l => l.TaxOffice)
                .HasMaxLength(BusinessLegalInfoConstraints.TaxOfficeMaxLength)
                .IsRequired();
        });

        builder.HasMany(b => b.Members).WithOne()
            .HasForeignKey(m => m.BusinessId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(b => b.Images).WithOne()
            .HasForeignKey(i => i.BusinessId).OnDelete(DeleteBehavior.Cascade);
    }
}
