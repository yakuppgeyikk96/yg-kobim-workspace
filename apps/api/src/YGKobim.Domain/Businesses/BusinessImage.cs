namespace YGKobim.Domain.Businesses;

public sealed class BusinessImage
{
    public Guid Id { get; private set; }
    public Guid BusinessId { get; private set; }
    public string StorageKey { get; private set; } = null!;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsCover { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private BusinessImage() { }

    internal static BusinessImage Create(
        Guid businessId,
        string storageKey,
        int width,
        int height,
        int sortOrder,
        bool isCover,
        DateTimeOffset now)
    {
        return new BusinessImage
        {
            Id = Guid.CreateVersion7(now),
            BusinessId = businessId,
            StorageKey = storageKey,
            Width = width,
            Height = height,
            SortOrder = sortOrder,
            IsCover = isCover,
            CreatedAt = now,
        };
    }

    internal void SetCover(bool isCover) => IsCover = isCover;

    internal void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
}
