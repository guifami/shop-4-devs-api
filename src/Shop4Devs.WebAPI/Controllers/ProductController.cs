using Microsoft.AspNetCore.Mvc;
using Shop4Devs.Application.Products;
using Shop4Devs.Domain;

namespace Shop4Devs.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ProductController(ProductService products) : ControllerBase
{
    /// <summary>Lista os produtos</summary>
    [HttpGet]
    public Task<IReadOnlyList<Product>> GetAll(CancellationToken cancellationToken) =>
        products.GetAllAsync(cancellationToken);

    /// <summary>Mostra um produto</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Product>> GetById(Guid id, CancellationToken cancellationToken) =>
        await products.GetByIdAsync(id, cancellationToken) is { } product ? product : NotFound();

    /// <summary>Cria um produto</summary>
    /// <remarks>A imagem é opcional e vai em base64, com até 2 MB.</remarks>
    [HttpPost]
    [ProducesResponseType<Product>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await products.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>Muda todos os dados de um produto</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, ProductRequest request, CancellationToken cancellationToken) =>
        await products.UpdateAsync(id, request, cancellationToken) ? NoContent() : NotFound();

    /// <summary>Apaga um produto</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken) =>
        await products.RemoveAsync(id, cancellationToken) ? NoContent() : NotFound();
}
