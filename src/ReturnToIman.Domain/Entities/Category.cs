using ReturnToIman.Domain.Common;

namespace ReturnToIman.Domain.Entities;

public class Category : BaseEntity
{
    private Category() { } // EF Core

//     CRUD	কোন constructor	কেন
// Create	public Category("name")	তুমি নতুন অবজেক্ট বানাচ্ছ, নিয়ম চেক হয়
// Read	private Category()	EF Core ডাটাবেস থেকে row পড়ে অবজেক্ট বানায়
// Update	private Category()	আগে পড়ে (এখানেই লাগে), তারপর বদলায়
// Delete	private Category()	আগে পড়ে (এখানেই লাগে), তারপর মোছে

    public Category(string name, string? icon = null, string? description = null)
    {
        Update(name, icon, description);
    }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public string? Description { get; private set; }

    public ICollection<Story> Stories { get; private set; } = new List<Story>();
    public ICollection<Video> Videos { get; private set; } = new List<Video>();

    public void Update(string name, string? icon, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name is required.");

        Name = name.Trim();
        Slug = SlugGenerator.Generate(Name);
        Icon = string.IsNullOrWhiteSpace(icon) ? null : icon.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
