using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReturnToIman.Application;
using ReturnToIman.Application.Common.Exceptions;
using ReturnToIman.Application.Features.Categories;
using ReturnToIman.Application.Features.Stats;
using ReturnToIman.Application.Features.Stories;
using ReturnToIman.Infrastructure;
using ReturnToIman.Infrastructure.Persistence;

namespace ReturnToIman.UnitTests.Application;

/// <summary>Exercises the application services through the real DI wiring on an isolated in-memory database.</summary>
public class ServiceTests : IAsyncLifetime
{
    private readonly ServiceProvider _provider;
    private readonly AsyncServiceScope _scope;

    public ServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:UseInMemory"] = "true",
                ["Database:InMemoryName"] = Guid.NewGuid().ToString() // isolated database per test
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddInfrastructure(config);

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateAsyncScope();
    }

    private T Get<T>() where T : notnull => _scope.ServiceProvider.GetRequiredService<T>();

    public async Task InitializeAsync() => await _provider.InitializeDatabaseAsync();

    public async Task DisposeAsync()
    {
        await _scope.DisposeAsync();
        await _provider.DisposeAsync();
    }

    [Fact]
    public async Task Default_categories_are_seeded()
    {
        var categories = await Get<ICategoryService>().GetAllAsync();
        Assert.Equal(6, categories.Count);
    }

    [Fact]
    public async Task Duplicate_category_name_is_a_conflict()
    {
        var service = Get<ICategoryService>();
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new SaveCategoryRequest("finding peace", null, null)));
    }

    [Fact]
    public async Task Submitted_story_is_hidden_until_published()
    {
        var category = (await Get<ICategoryService>().GetAllAsync())[0];
        var stories = Get<IStoryService>();

        var submitted = await stories.SubmitAsync(new SubmitStoryRequest(
            "How I found my way back", new string('a', 80), "Yusuf", category.Id, "Short summary", null));

        Assert.Empty((await stories.GetPublishedAsync(new StoryQuery())).Items);
        await Assert.ThrowsAsync<NotFoundException>(() => stories.ReadBySlugAsync(submitted.Slug));

        await stories.PublishAsync(submitted.Id);
        var read = await stories.ReadBySlugAsync(submitted.Slug);

        Assert.Equal(1, read.ViewCount);
        Assert.Single((await stories.GetPublishedAsync(new StoryQuery())).Items);

        var stats = await Get<IStatsService>().GetAsync();
        Assert.Equal(1, stats.PublishedStories);
        Assert.Equal(1, stats.TotalViews);
    }

    // [নমুনা গল্প: পরীক্ষা] দুবার চালালেও ৩টাই দেখা যায়, নতুনটা উপরে, আর অপেক্ষারটা দেখা যায় না।
    [Fact]
    public async Task Sample_stories_are_added_once_and_pending_one_is_hidden()
    {
        await _provider.AddSampleStoriesAsync();
        await _provider.AddSampleStoriesAsync();
        var stories = Get<IStoryService>();

        var published = (await stories.GetPublishedAsync(new StoryQuery())).Items;
        Assert.Equal(3, published.Count);
        Assert.Equal("নমুনা: একটা আয়াত", published[0].Title);
        Assert.Equal(4, (await stories.GetAllAsync(new StoryQuery())).TotalCount);
    }

    [Fact]
    public async Task Invalid_story_fails_validation()
    {
        await Assert.ThrowsAsync<ValidationException>(() => Get<IStoryService>().SubmitAsync(
            new SubmitStoryRequest("", "too short", "", Guid.Empty, null, null)));
    }

    [Fact]
    public async Task Category_with_stories_cannot_be_deleted()
    {
        var categories = Get<ICategoryService>();
        var category = (await categories.GetAllAsync())[0];
        await Get<IStoryService>().SubmitAsync(new SubmitStoryRequest(
            "A story", new string('b', 80), "Maryam", category.Id, null, null));

        await Assert.ThrowsAsync<ConflictException>(() => categories.DeleteAsync(category.Id));
    }
}
