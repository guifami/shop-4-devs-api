namespace Shop4Devs.Domain;

/// <param name="PasswordHash">Never leaves the server.</param>
public sealed record User(Guid Id, string Name, string Email, string PasswordHash);
