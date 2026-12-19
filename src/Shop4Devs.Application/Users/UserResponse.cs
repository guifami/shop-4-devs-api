using Shop4Devs.Domain;

namespace Shop4Devs.Application.Users;

/// <summary>What the API shows about a user: everything but the password.</summary>
public sealed record UserResponse(Guid Id, string Name, string Email)
{
    internal static UserResponse From(User user) => new(user.Id, user.Name, user.Email);
}
