using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Shop4Devs.Application.Categories;
using Shop4Devs.Application.Products;
using Shop4Devs.Application.Users;

namespace Shop4Devs.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services
            .AddScoped<CategoryService>()
            .AddScoped<ProductService>()
            .AddScoped<UserService>()
            .AddValidatorsFromAssemblyContaining<CategoryRequest>(includeInternalTypes: true);
}
