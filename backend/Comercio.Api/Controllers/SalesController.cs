using Comercio.Api.Interfaces;
using Comercio.Api.Models.Requests;
using Comercio.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/sales")]
public sealed class SalesController : ControllerBase
{
    private const string CookieName = "comercio_session";

    private readonly IAuthService _authService;
    private readonly ISaleService _saleService;

    public SalesController(
        IAuthService authService,
        ISaleService saleService)
    {
        _authService = authService;
        _saleService = saleService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaleCreateRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "La sesión de usuario no es válida."
            });
        }

        try
        {
            long saleId = await _saleService.CreateAsync(
                request,
                user.Id,
                cancellationToken
            );

            return Ok(new
            {
                saleId,
                message = "La venta se registró correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    private async Task<AuthenticatedUser?> GetAuthenticatedUserAsync(
        CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue(
            CookieName,
            out string? token))
        {
            return null;
        }

        var user = await _authService.GetSessionUserAsync(
            token,
            cancellationToken
        );

        if (user is null)
        {
            Response.Cookies.Delete(CookieName);
        }

        return user;
    }
}
