using System.Text;

namespace ReturnToIman.Domain.Common;

public static class SlugGenerator
{
    public static string Generate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Cannot create a slug from an empty value.");

        var sb = new StringBuilder(value.Length);
        var lastWasDash = false;

        foreach (var c in value.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c))
            {
                sb.Append(c);
                lastWasDash = false;
            }
            else if (!lastWasDash && sb.Length > 0)
            {
                sb.Append('-');
                lastWasDash = true;
            }
        }

        var slug = sb.ToString().TrimEnd('-');
        if (slug.Length == 0)
            throw new DomainException($"'{value}' does not contain characters usable in a slug.");

        return slug;
    }
}

// তোমার প্রজেক্টে slug আছে শুধু Story আর Category-তে, কারণ এগুলো পাবলিক, মানুষ পড়বে আর শেয়ার করবে। কিন্তু স্টোরি edit, delete বা publish করার API এখনো Id দিয়েই কাজ করে।

// এক লাইনে: পেজটা যদি মানুষ শেয়ার করে, bookmark করে, বা Google থেকে খুঁজে পায়, তাহলে slug দাও। শুধু ভিতরের কাজের জন্য হলে Id-ই যথেষ্ট।
//Slug লাগে যখন একটা নির্দিষ্ট পেজের স্থায়ী ঠিকানা (URL) দরকার। অর্থাৎ যখন একটা পেজ শেয়ার করা হবে, সেভ (bookmark) করা হবে, বা Google থেকে মানুষ সরাসরি ওই পেজে আসবে।

//এক লাইনে: যে ক্লাসের নিজস্ব ডাটা নেই আর একটাই নিয়ম, তাকে static রাখো। যদি পরে নিয়ম বদলানো বা mock করার দরকার পড়ে, তখন interface দিয়ে normal class বানাও।

//তোমার প্রজেক্টে এখন slug-এর একটাই নিয়ম, তাই static ঠিক আছে। .NET-এর নিজের Math ক্লাসও একই কারণে static: Math.Max(3, 5) লিখতে new Math() করতে হয় না।

//তাহলে normal class কখন ভালো?

// যদি slug বানানোর নিয়ম বদলানোর দরকার হয়। যেমন ইংরেজির জন্য এক নিয়ম, বাংলার জন্য আরেক নিয়ম। অথবা টেস্টে আসল জিনিসের বদলে নকল (mock) বসাতে চাও। তখন interface আর normal class বানিয়ে DI দিয়ে দেওয়া ভালো:

// csharp
// public interface ISlugGenerator { string Generate(string value); }
// public class EnglishSlugGenerator : ISlugGenerator { ... }
// public class BanglaSlugGenerator  : ISlugGenerator { ... }

// পুরো প্রক্রিয়া একটা উদাহরণে: "  Hi, World!! "
// ধাপ	অক্ষর	কী হলো	ঝুড়ি (sb)
// Trim + Lower	—	"hi, world!!"	""
// 1	h	অক্ষর → রাখো	h
// 2	i	অক্ষর → রাখো	hi
// 3	,	অক্ষর না, আগেরটা - না → -	hi-
// 4	 	অক্ষর না, কিন্তু আগেরটা - → বাদ	hi-
// 5–9	world	অক্ষর → রাখো	hi-world
// 10	!	অক্ষর না → -	hi-world-
// 11	!	আগেরটা - → বাদ	hi-world-
// TrimEnd	—	শেষের - কাটো	hi-world ✅

//static class tokhon lage jkon just input and output ar drkar hoi