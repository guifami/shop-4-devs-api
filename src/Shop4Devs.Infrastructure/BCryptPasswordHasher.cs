using Shop4Devs.Application.Users;

namespace Shop4Devs.Infrastructure;

internal sealed class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
}
