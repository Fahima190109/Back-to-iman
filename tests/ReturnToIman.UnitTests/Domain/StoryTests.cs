using ReturnToIman.Domain.Common;
using ReturnToIman.Domain.Entities;
using ReturnToIman.Domain.Enums;

namespace ReturnToIman.UnitTests.Domain;

public class StoryTests
{
    private static Story NewStory() => new("My Journey Home", new string('x', 60), "Aisha", Guid.NewGuid());

    [Fact]
    public void New_story_is_pending_with_slug()
    {
        var story = NewStory();

        Assert.Equal(StoryStatus.Pending, story.Status);
        Assert.StartsWith("my-journey-home-", story.Slug);
    }

    [Fact]
    public void Publish_sets_status_and_date()
    {
        var story = NewStory();
        var now = new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc);

        story.Publish(now);

        Assert.Equal(StoryStatus.Published, story.Status);
        Assert.Equal(now, story.PublishedAt);
    }

    [Fact]
    public void Publishing_twice_throws()
    {
        var story = NewStory();
        story.Publish(DateTime.UtcNow);

        Assert.Throws<DomainException>(() => story.Publish(DateTime.UtcNow));
    }

    [Fact]
    public void Reject_requires_reason_and_clears_publish_date()
    {
        var story = NewStory();
        story.Publish(DateTime.UtcNow);

        Assert.Throws<DomainException>(() => story.Reject(" "));
        story.Reject("Off topic");

        Assert.Equal(StoryStatus.Rejected, story.Status);
        Assert.Null(story.PublishedAt);
        Assert.Equal("Off topic", story.RejectionReason);
    }

    [Fact]
    public void Views_only_count_on_published_stories()
    {
        var story = NewStory();
        Assert.Throws<DomainException>(story.RegisterView);

        story.Publish(DateTime.UtcNow);
        story.RegisterView();

        Assert.Equal(1, story.ViewCount);
    }

    [Theory]
    [InlineData("Repentance & Tawbah", "repentance-tawbah")]
    [InlineData("  Finding   Peace!! ", "finding-peace")]
    public void Slug_generator_normalizes(string input, string expected)
        => Assert.Equal(expected, SlugGenerator.Generate(input));
}
