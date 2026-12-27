using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReturnToIman.Domain.Entities;

namespace ReturnToIman.Infrastructure.Persistence;

// [নমুনা গল্প: ধাপ ১/২] স্টোরকিপার: পরীক্ষার জন্য ফ্রিজে কয়েকটা বানানো গল্প রাখে।
// কেন: ডেটাবেস খালি থাকলে হোম পেজে দেখানোর কিছু থাকে না, পেজ ঠিক চলছে কি না বোঝাও যায় না।
// কেন Infrastructure স্তরে: ডেটাবেসে সরাসরি কিছু রাখা এই স্তরের কাজ।
// পরের ধাপ: Program.cs
public static class SampleStories
{
    public static async Task AddSampleStoriesAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = scope.ServiceProvider.GetRequiredService<TimeProvider>().GetUtcNow().UtcDateTime;

        // একটা গল্পও আগে থেকে থাকলে কিছু করো না। তাই বারবার চালালেও দুবার জমা হয় না।
        if (await db.Stories.AnyAsync(ct))
            return;

        // প্রতিটি গল্পে একটা ক্যাটাগরি লাগে, তাই প্রথমটা নিলাম। একটাও না থাকলে থেমে যাও।
        var category = await db.Categories.OrderBy(c => c.Name).FirstOrDefaultAsync(ct);
        if (category is null)
            return;

        var first = NewStory("নমুনা: ফজরের আজান", "অনেক দিন পর এক ভোরে আজান শুনে উঠে দাঁড়ালাম।", category.Id);
        var second = NewStory("নমুনা: পুরোনো জায়নামাজ", "আলমারির কোণে দাদির জায়নামাজটা খুঁজে পেলাম।", category.Id);
        var third = NewStory("নমুনা: একটা আয়াত", "একটা আয়াতের অর্থ পড়ে অনেকক্ষণ চুপ করে ছিলাম।", category.Id);

        // এটা প্রকাশ করছি না, তাই Pending (অপেক্ষায়)। হোমে এটা আসার কথা নয়।
        var waiting = NewStory("নমুনা: অপেক্ষায় থাকা গল্প", "এই গল্প এখনো অনুমোদন পায়নি।", category.Id);

        // আলাদা দিনে প্রকাশ, যাতে নতুন গল্প উপরে আসে কি না দেখা যায়।
        first.Publish(now.AddDays(-2));
        second.Publish(now.AddDays(-1));
        third.Publish(now);

        db.Stories.AddRange(first, second, third, waiting);
        await db.SaveChangesAsync(ct);
    }

    private static Story NewStory(string title, string summary, Guid categoryId) => new(
        title,
        content: summary + " এটা কোনো আসল মানুষের গল্প নয়, শুধু সাইট পরীক্ষা করার জন্য লেখা।",
        authorName: "নমুনা লেখক",
        categoryId,
        summary: summary);
}
