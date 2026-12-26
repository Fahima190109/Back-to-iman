using ReturnToIman.Domain.Enums;

namespace ReturnToIman.Application.Abstractions.Identity;

// [কাজ ০-ক: ধাপ ২/৬] চুক্তি: "কে কল করছে" তা জানার উপায় থাকতে হবে।
// এখানে শুধু কী লাগবে তা লেখা, কীভাবে হবে তা নয়। তাই Application স্তর ওয়েবের কিছু জানে না।
// পরের ধাপ: CurrentUser.cs
/// <summary>Who is making the current request. Id and Role are null for a visitor.</summary>
public interface ICurrentUser
{
    // লগইন করা আছে কি না
    bool IsAuthenticated { get; }
    // কোন মানুষ। ? মানে খালি থাকতে পারে (ভিজিটর)
    Guid? Id { get; }
    // তার পদ কী
    UserRole? Role { get; }
}
