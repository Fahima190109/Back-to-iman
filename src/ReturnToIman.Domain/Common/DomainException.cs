namespace ReturnToIman.Domain.Common;

/// <summary>
/// Thrown when a business rule inside the domain model is violated.
/// </summary>
public class DomainException(string message) : Exception(message);
