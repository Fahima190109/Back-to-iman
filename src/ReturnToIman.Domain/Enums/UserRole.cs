namespace ReturnToIman.Domain.Enums;

// [কাজ ০-ক: ধাপ ১/৬] পদের তালিকা। ভিজিটরের কোনো পদ নেই, কারণ সে লগইন করেনি।
// পরের ধাপ: ICurrentUser.cs
/// <summary>A visitor has no role: visitors are simply not signed in.</summary>
public enum UserRole
{
    Member = 0,
    Moderator = 1,
    Admin = 2
}
