using FluentValidation;
using Shop4Devs.Domain;

namespace Shop4Devs.Application.Categories;

public sealed class CategoryService(ICategoryRepository categories, IValidator<CategoryRequest> validator)
{
    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken) =>
        categories.GetAllAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        categories.GetByIdAsync(id, cancellationToken);

    public async Task<Category> CreateAsync(CategoryRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var category = new Category(0, request.Name);
        return category with { Id = await categories.CreateAsync(category, cancellationToken) };
    }

    public async Task<bool> UpdateAsync(int id, CategoryRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        return await categories.UpdateAsync(new Category(id, request.Name), cancellationToken);
    }

    public Task<bool> RemoveAsync(int id, CancellationToken cancellationToken) =>
        categories.RemoveAsync(id, cancellationToken);
}
