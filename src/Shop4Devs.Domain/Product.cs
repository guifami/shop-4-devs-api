namespace Shop4Devs.Domain;

/// <param name="Image">The picture file itself, or null when there is none.</param>
public sealed record Product(
    Guid Id,
    int CategoryId,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    byte[]? Image);
