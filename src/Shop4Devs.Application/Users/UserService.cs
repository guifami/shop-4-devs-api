using FluentValidation;
using Shop4Devs.Domain;

namespace Shop4Devs.Application.Users;

public sealed class UserService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IValidator<UserRequest> validator)
{
    public async Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await users.GetByIdAsync(id, cancellationToken) is { } user ? UserResponse.From(user) : null;

    public async Task<UserResponse?> GetByNameAsync(string name, CancellationToken cancellationToken) =>
        await users.GetByNameAsync(name, cancellationToken) is { } user ? UserResponse.From(user) : null;

    public async Task<UserResponse> CreateAsync(UserRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var user = new User(
            Guid.CreateVersion7(), request.Name, request.Email, passwordHasher.Hash(request.Password));
        await users.CreateAsync(user, cancellationToken);
        return UserResponse.From(user);
    }
}
