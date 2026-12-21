using YGKobim.Domain.Categories;

namespace YGKobim.Domain.Businesses;

public sealed class Business
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Summary { get; private set; }
    public string? Description { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;
    public BusinessAddress Address { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public string? Email { get; private set; }
    public string? Website { get; private set; }
    public string? LogoKey { get; private set; }
    public BusinessLegalInfo? LegalInfo { get; private set; }
    public BusinessStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private readonly List<BusinessMember> _members = [];
    public IReadOnlyCollection<BusinessMember> Members => _members;

    private readonly List<BusinessImage> _images = [];
    public IReadOnlyCollection<BusinessImage> Images => _images;

    private Business() { }

    public static Business Create(
        string name,
        string slug,
        int categoryId,
        BusinessAddress address,
        string phone,
        Guid ownerUserId,
        DateTimeOffset now
    )
    {
        var business = new Business
        {
            Id = Guid.CreateVersion7(now),
            Name = name.Trim(),
            Slug = slug,
            CategoryId = categoryId,
            Address = address,
            Phone = phone.Trim(),
            Status = BusinessStatus.Draft,
            CreatedAt = now,
        };

        business._members.Add(
            BusinessMember.Create(
                business.Id,
                ownerUserId,
                BusinessRole.Owner,
                now
            )
        );

        return business;
    }

    public void AddImage(string storageKey, int width, int height, DateTimeOffset now)
    {
        var isFirst = _images.Count == 0;

        _images.Add(
            BusinessImage.Create(Id, storageKey, width, height, _images.Count, isFirst, now));
        UpdatedAt = now;
    }

    public void SetCoverImage(Guid imageId, DateTimeOffset now)
    {
        if (!_images.Exists(image => image.Id == imageId))
        {
            throw new InvalidOperationException("The image does not belong to this business.");
        }

        foreach (var image in _images)
        {
            image.SetCover(image.Id == imageId);
        }

        UpdatedAt = now;
    }

    public void SetLegalInfo(BusinessLegalInfo legalInfo, DateTimeOffset now)
    {
        LegalInfo = legalInfo;
        UpdatedAt = now;
    }
}
