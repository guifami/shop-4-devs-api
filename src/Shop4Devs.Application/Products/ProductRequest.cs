using FluentValidation;
using Shop4Devs.Domain;

namespace Shop4Devs.Application.Products;

public sealed record ProductRequest(
    int CategoryId,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    byte[]? Image)
{
    internal Product ToProduct(Guid id) => new(id, CategoryId, Name, Description, Price, Stock, Image);
}

internal sealed class ProductRequestValidator : AbstractValidator<ProductRequest>
{
    private const int MaximumImageBytes = 2 * 1024 * 1024;

    public ProductRequestValidator()
    {
        RuleFor(request => request.CategoryId).GreaterThan(0);
        RuleFor(request => request.Name).NotEmpty().Length(3, 100);
        RuleFor(request => request.Description).NotEmpty().Length(20, 1000);
        RuleFor(request => request.Price).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, ignoreTrailingZeros: true);
        RuleFor(request => request.Stock).GreaterThanOrEqualTo(0);
        RuleFor(request => request.Image)
            .Must(image => image is null || image.Length <= MaximumImageBytes)
            .WithMessage("'Image' deve ter no máximo 2 MB.");
    }
}
