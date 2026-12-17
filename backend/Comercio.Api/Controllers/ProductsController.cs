using Comercio.Api.Exceptions;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // --------------------------------------------------------
    // GET /api/products
    // --------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ProductSearchRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.SearchAsync(
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // GET /api/products/{id}
    // --------------------------------------------------------

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Product>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        var product = await _service.GetByIdAsync(
            id,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // --------------------------------------------------------
    // GET /api/products/barcode/{code}
    // --------------------------------------------------------

    [HttpGet("barcode/{code}")]
    public async Task<ActionResult<Product>> GetByBarcode(
        string code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return BadRequest(new
            {
                error = "El código de barras es obligatorio."
            });
        }

        var product = await _service.GetByBarcodeAsync(
            code,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound(new
            {
                error = "No se encontró un producto activo con ese código de barras."
            });
        }

        return Ok(product);
    }

    // --------------------------------------------------------
    // POST /api/products
    // --------------------------------------------------------

    [HttpPost]
    public async Task<ActionResult<Product>> Create(
        ProductWriteRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await _service.CreateAsync(
                request,
                cancellationToken
            );

            return CreatedAtAction(
                nameof(GetById),
                                   new { id = product.Id },
                                   product
            );
        }
        catch (ProductConflictException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // --------------------------------------------------------
    // PUT /api/products/{id}
    // --------------------------------------------------------

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        ProductWriteRequest request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        try
        {
            var updated = await _service.UpdateAsync(
                id,
                request,
                cancellationToken
            );

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (ProductConflictException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // --------------------------------------------------------
    // DELETE /api/products/{id}
    // Baja lógica
    // --------------------------------------------------------

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Deactivate(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        var deactivated = await _service.DeactivateAsync(
            id,
            cancellationToken
        );

        if (!deactivated)
        {
            return NotFound();
        }

        return NoContent();
    }
}
