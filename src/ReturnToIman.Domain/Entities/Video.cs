using ReturnToIman.Domain.Common;

namespace ReturnToIman.Domain.Entities;

public class Video : BaseEntity
{
    private Video() { } // EF Core

    public Video(string title, string videoUrl, Guid categoryId, string? description = null,
        string? thumbnailUrl = null, int durationSeconds = 0)
    {
        Update(title, videoUrl, categoryId, description, thumbnailUrl, durationSeconds);
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string VideoUrl { get; private set; } = string.Empty;
    public string? ThumbnailUrl { get; private set; }
    public int DurationSeconds { get; private set; }
    public bool IsPublished { get; private set; }
    public int ViewCount { get; private set; }

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public void Update(string title, string videoUrl, Guid categoryId, string? description,
        string? thumbnailUrl, int durationSeconds)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Video title is required.");
        if (!Uri.TryCreate(videoUrl, UriKind.Absolute, out _))
            throw new DomainException("Video URL must be an absolute URL.");
        if (categoryId == Guid.Empty)
            throw new DomainException("Video must belong to a category.");
        if (durationSeconds < 0)
            throw new DomainException("Duration cannot be negative.");

        Title = title.Trim();
        VideoUrl = videoUrl.Trim();
        CategoryId = categoryId;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        ThumbnailUrl = string.IsNullOrWhiteSpace(thumbnailUrl) ? null : thumbnailUrl.Trim();
        DurationSeconds = durationSeconds;
    }

    public void Publish() => IsPublished = true;
    public void Unpublish() => IsPublished = false;

    public void RegisterView()
    {
        if (!IsPublished)
            throw new DomainException("Only published videos can be viewed.");
        ViewCount++;
    }
}
