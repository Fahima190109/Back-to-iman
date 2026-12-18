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
