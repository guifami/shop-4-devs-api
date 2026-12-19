using FluentValidation;
using Shop4Devs.Domain;

namespace Shop4Devs.Application.Products;

public sealed class ProductService(IProductRepository products, IValidator<ProductRequest> validator)
{
    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) =>
        products.GetAllAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        products.GetByIdAsync(id, cancellationToken);

    public async Task<Product> CreateAsync(ProductRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var product = request.ToProduct(Guid.CreateVersion7());
        await products.CreateAsync(product, cancellationToken);
        return product;
    }

    public async Task<bool> UpdateAsync(Guid id, ProductRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        return await products.UpdateAsync(request.ToProduct(id), cancellationToken);
    }

    public Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken) =>
        products.RemoveAsync(id, cancellationToken);
}
