namespace ReturnToIman.Domain.Common;

/// <summary>
/// Base type for every aggregate/entity. Audit fields are set by the persistence layer.
/// </summary>
// সব এন্টিটিরই Id আর তৈরি/আপডেটের সময় লাগে। BaseEntity না থাকলে Story, Category, Video, User, চারটা ক্লাসেই একই তিন লাইন বারবার লিখতে হতো।

// এটাকে বলে DRY নীতি (Don't Repeat Yourself): একই কোড বারবার না লেখা। পরে যদি Id-এর টাইপ বদলাতে হয়, চার জায়গায় না বদলে শুধু এক জায়গায় বদলালেই হবে।
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    //DateTime? atar mane null o hote pare
}
// ইন্টারভিউতে প্রায়ই আসে: Interface না দিয়ে Abstract class কেন?
// Interface শুধু একটা চুক্তি: "তোমার মধ্যে এটা থাকতে হবে"। কোড প্রতিটা ক্লাসকে নিজে লিখতে হয়।
// Abstract class-এ আসল ডাটা আর কোড রাখা যায়, যেটা child ক্লাসগুলো সরাসরি পেয়ে যায়। যেমন Guid.NewGuid() দিয়ে Id তৈরি।

// এখানে আমাদের দরকার সবার মধ্যে একই প্রপার্টি আর ডিফল্ট মান শেয়ার করা। তাই abstract class-ই সঠিক পছন্দ।

// abstract class একটা অসম্পূর্ণ ক্লাস। এর মধ্যে এমন কিছু থাকতে পারে যার কাজ (কোড) লেখা নেই। অসম্পূর্ণ জিনিস থেকে অবজেক্ট বানালে সেটা 
// ঠিকমতো কাজ করতে পারবে না, তাই C# কম্পাইলার এটা আটকে দেয়।

// একটা মজার তথ্য (ইন্টারভিউতে আসে)

// Abstract class-এর constructor থাকতে পারে। সরাসরি new করা না গেলেও child-এর অবজেক্ট তৈরির সময় parent-এর constructor আগে চলে:

// csharp
// var c = new Category("Faith");
// ১. আগে BaseEntity-র অংশ তৈরি হয় → Id = Guid.NewGuid()
// ২. তারপর Category-র অংশ তৈরি হয় → Name = "Faith"

// Often asked in interviews: Why an Abstract class instead of an Interface?
// An Interface is just a contract: "you must have this in you". Each class has to write the code itself.
// An Abstract class can hold actual data and code, which the child classes get directly. For example, creating the Id with Guid.NewGuid().

// Here we need to share the same properties and default values among all of them. So an abstract class is the right choice.

// An abstract class is an incomplete class. It can contain things whose work (code) is not written. If an object is created from an incomplete thing,
// it won't be able to work properly, so the C# compiler prevents it.

// An interesting fact (asked in interviews)

// An Abstract class can have a constructor. Even though you can't use new on it directly, the parent's constructor runs first when the child's object is created:

// csharp
// var c = new Category("Faith");
// 1. First, the BaseEntity part is created → Id = Guid.NewGuid()
// 2. Then the Category part is created → Name = "Faith"