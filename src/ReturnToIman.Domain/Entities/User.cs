using ReturnToIman.Domain.Common;

namespace ReturnToIman.Domain.Entities;

public class User : BaseEntity
{
    private User() { } // EF Core

    public User(string name, string email)
    {
        Rename(name);
        ChangeEmail(email);
    }

    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    public ICollection<Story> Stories { get; private set; } = new List<Story>();

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("User name is required.");
        Name = name.Trim();
    }

    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("A valid email is required.");
        Email = email.Trim().ToLowerInvariant();
    }
}
