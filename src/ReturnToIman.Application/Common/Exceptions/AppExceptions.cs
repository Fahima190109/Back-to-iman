namespace ReturnToIman.Application.Common.Exceptions;

/// <summary>Requested resource does not exist (HTTP 404).</summary>
public class NotFoundException(string resource, object key)
    : Exception($"{resource} '{key}' was not found.");

/// <summary>Request conflicts with the current state, e.g. a duplicate (HTTP 409).</summary>
public class ConflictException(string message) : Exception(message);
