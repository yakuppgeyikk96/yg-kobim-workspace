namespace YGKobim.Domain.Categories;

public sealed class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int? ParentId { get; private set; }
    public Category? Parent { get; private set; }

    private Category() { }

    public static Category CreateRoot(string name, string slug)
    {
        return new Category
        {
            Name = name.Trim(),
            Slug = slug.Trim(),
        };
    }

    public static Category CreateChild(Category parent, string name, string slug)
    {
        if (parent.ParentId is not null || parent.Parent is not null)
        {
            throw new InvalidOperationException("Categories can only be two levels deep.");
        }

        return new Category
        {
            Name = name.Trim(),
            Slug = slug.Trim(),
            Parent = parent,
        };
    }
}
