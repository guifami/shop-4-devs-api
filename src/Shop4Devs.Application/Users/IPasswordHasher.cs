namespace Shop4Devs.Application.Users;

public interface IPasswordHasher
{
    string Hash(string password);
}
