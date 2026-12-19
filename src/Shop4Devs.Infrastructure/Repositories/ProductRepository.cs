using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using Shop4Devs.Domain;

namespace Shop4Devs.Infrastructure.Repositories;

internal sealed class ProductRepository(DbConnection connection) : IProductRepository
{
    private const string Select =
        "SELECT Id, CategoryId, Name, Description, Price, Stock, Image FROM TB_PRODUTOS";

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) =>
        [.. await connection.QueryAsync<Product>(new CommandDefinition(
            $"{Select} ORDER BY Name, Id",
            cancellationToken: cancellationToken))];

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        connection.QuerySingleOrDefaultAsync<Product>(new CommandDefinition(
            $"{Select} WHERE Id = @id",
            new { id },
            cancellationToken: cancellationToken));

    public Task CreateAsync(Product product, CancellationToken cancellationToken) =>
        StoreAsync(
            """
            INSERT INTO TB_PRODUTOS (Id, CategoryId, Name, Description, Price, Stock, Image)
            VALUES (@Id, @CategoryId, @Name, @Description, @Price, @Stock, @Image)
            """,
            product,
            cancellationToken);

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken) =>
        await StoreAsync(
            """
            UPDATE TB_PRODUTOS
            SET CategoryId = @CategoryId, Name = @Name, Description = @Description,
                Price = @Price, Stock = @Stock, Image = @Image
            WHERE Id = @Id
            """,
            product,
            cancellationToken) == 1;

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken) =>
        await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM TB_PRODUTOS WHERE Id = @id",
            new { id },
            cancellationToken: cancellationToken)) == 1;

    private async Task<int> StoreAsync(string sql, Product product, CancellationToken cancellationToken)
    {
        try
        {
            return await connection.ExecuteAsync(new CommandDefinition(
                sql, product, cancellationToken: cancellationToken));
        }
        catch (SqlException exception) when (exception.IsBrokenReference)
        {
            throw new ConflictException("A categoria do produto não existe.", exception);
        }
    }
}
