using ReturnToIman.Domain.Common;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Domain.Entities;

/// <summary>
/// A personal "return to iman" story. New stories start as Pending and must be moderated.
/// </summary>
public class Story : BaseEntity
{
    private Story() { } // EF Core

    // [রহিমের গল্প: ধাপ ৩/৪] নিয়মের খাতা: ম্যানেজার new Story(...) লিখলে এই কোড চলে।
    // পরের ধাপ: Repositories.cs-এর Add
    public Story(string title, string content, string authorName, Guid categoryId, Guid? authorId = null, string? summary = null)
    {
        Edit(title, content, summary, categoryId);
        SetAuthor(authorName, authorId);
        // নতুন গল্প সবসময় "অপেক্ষায়" থাকে, সরাসরি প্রকাশ হয় না
        Status = StoryStatus.Pending;
    }

    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Summary { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public string AuthorName { get; private set; } = string.Empty;

    public Guid? AuthorId { get; private set; }
    public User? Author { get; private set; }

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public StoryStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public int ViewCount { get; private set; }

    public void Edit(string title, string content, string? summary, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Story title is required.");
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Story content is required.");
        if (categoryId == Guid.Empty)
            throw new DomainException("Story must belong to a category.");

        Title = title.Trim();
        Slug = $"{SlugGenerator.Generate(Title)}-{Id.ToString("N")[..8]}";
        Content = content.Trim();
        Summary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim();
        CategoryId = categoryId;
    }

    public void Publish(DateTime utcNow)
    {
        if (Status == StoryStatus.Published)
            throw new DomainException("Story is already published.");

        Status = StoryStatus.Published;
        RejectionReason = null;
        PublishedAt = utcNow;
    }

    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("A rejection reason is required.");
        if (Status == StoryStatus.Rejected)
            throw new DomainException("Story is already rejected.");

        Status = StoryStatus.Rejected;
        RejectionReason = reason.Trim();
        PublishedAt = null;
    }

    public void RegisterView()
    {
        if (Status != StoryStatus.Published)
            throw new DomainException("Only published stories can be viewed.");
        ViewCount++;
    }

    private void SetAuthor(string authorName, Guid? authorId)
    {
        if (string.IsNullOrWhiteSpace(authorName))
            throw new DomainException("Author name is required.");
        AuthorName = authorName.Trim();
        AuthorId = authorId;
    }
}
