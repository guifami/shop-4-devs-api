namespace Shop4Devs.Domain;

/// <summary>The request is valid, but not with the data that is stored now.</summary>
public sealed class ConflictException(string message, Exception? cause = null) : Exception(message, cause);
