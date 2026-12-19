using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using Shop4Devs.Domain;

namespace Shop4Devs.Infrastructure.Repositories;

internal sealed class UserRepository(DbConnection connection) : IUserRepository
{
    private const string Select = "SELECT Id, Name, Email, Password AS PasswordHash FROM TB_USUARIOS";

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition(
            $"{Select} WHERE Id = @id",
            new { id },
            cancellationToken: cancellationToken));

    public Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken) =>
        connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition(
            $"{Select} WHERE Name = @name",
            new { name },
            cancellationToken: cancellationToken));

    public async Task CreateAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            await connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO TB_USUARIOS (Id, Name, Email, Password)
                VALUES (@Id, @Name, @Email, @PasswordHash)
                """,
                user,
                cancellationToken: cancellationToken));
        }
        catch (SqlException exception) when (exception.IsDuplicate)
        {
            throw new ConflictException("Usuário já existe!", exception);
        }
    }
}
