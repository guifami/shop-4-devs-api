namespace Shop4Devs.Domain;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken);

    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <returns>The id that the database created.</returns>
    Task<int> CreateAsync(Category category, CancellationToken cancellationToken);

    /// <returns>False when the category does not exist.</returns>
    Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken);

    /// <returns>False when the category does not exist.</returns>
    /// <exception cref="ConflictException">The category still has products.</exception>
    Task<bool> RemoveAsync(int id, CancellationToken cancellationToken);
}

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <exception cref="ConflictException">The category does not exist.</exception>
    Task CreateAsync(Product product, CancellationToken cancellationToken);

    /// <returns>False when the product does not exist.</returns>
    /// <exception cref="ConflictException">The category does not exist.</exception>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken);

    /// <returns>False when the product does not exist.</returns>
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken);
}

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken);

    /// <exception cref="ConflictException">The name or the e-mail is taken.</exception>
    Task CreateAsync(User user, CancellationToken cancellationToken);
}
