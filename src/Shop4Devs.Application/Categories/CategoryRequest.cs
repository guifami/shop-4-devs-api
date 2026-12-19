using FluentValidation;

namespace Shop4Devs.Application.Categories;

public sealed record CategoryRequest(string Name);

internal sealed class CategoryRequestValidator : AbstractValidator<CategoryRequest>
{
    public CategoryRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().Length(3, 100);
    }
}
