using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using Shop4Devs.Domain;

namespace Shop4Devs.Infrastructure.Repositories;

internal sealed class CategoryRepository(DbConnection connection) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken) =>
        [.. await connection.QueryAsync<Category>(new CommandDefinition(
            "SELECT Id, Name FROM TB_CATEGORIAS ORDER BY Name",
            cancellationToken: cancellationToken))];

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        connection.QuerySingleOrDefaultAsync<Category>(new CommandDefinition(
            "SELECT Id, Name FROM TB_CATEGORIAS WHERE Id = @id",
            new { id },
            cancellationToken: cancellationToken));

    public Task<int> CreateAsync(Category category, CancellationToken cancellationToken) =>
        connection.QuerySingleAsync<int>(new CommandDefinition(
            "INSERT INTO TB_CATEGORIAS (Name) OUTPUT inserted.Id VALUES (@Name)",
            category,
            cancellationToken: cancellationToken));

    public async Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken) =>
        await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE TB_CATEGORIAS SET Name = @Name WHERE Id = @Id",
            category,
            cancellationToken: cancellationToken)) == 1;

    public async Task<bool> RemoveAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await connection.ExecuteAsync(new CommandDefinition(
                "DELETE FROM TB_CATEGORIAS WHERE Id = @id",
                new { id },
                cancellationToken: cancellationToken)) == 1;
        }
        catch (SqlException exception) when (exception.IsBrokenReference)
        {
            throw new ConflictException("A categoria ainda tem produtos.", exception);
        }
    }
}
