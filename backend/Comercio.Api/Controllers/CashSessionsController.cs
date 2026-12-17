using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/cash-sessions")]
public sealed class CashSessionsController : ControllerBase
{
    private const string CookieName = "comercio_session";

    private readonly IAuthService _authService;
    private readonly ICashSessionService _service;

    public CashSessionsController(
        IAuthService authService,
        ICashSessionService service)
    {
        _authService = authService;
        _service = service;
    }

    // --------------------------------------------------------
    // Obtener la sesión actual
    // --------------------------------------------------------

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent(
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
            return Unauthorized();

        try
        {
            var session = await _service.GetCurrentAsync(
                cancellationToken
            );

            return Ok(new
            {
                authenticatedUser = user,
                session
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // Abrir una sesión
    // --------------------------------------------------------

    [HttpPost("open")]
    public async Task<IActionResult> Open(
        OpenCashSessionRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
            return Unauthorized();

        try
        {
            var session = await _service.OpenAsync(
                user.Id,
                request.OpeningAmount,
                cancellationToken
            );

            return Created(
                "/api/cash-sessions/current",
                session
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // Cerrar la sesión actual
    // --------------------------------------------------------

    [HttpPost("close")]
    public async Task<IActionResult> Close(
        CloseCashSessionRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
            return Unauthorized();

        try
        {
            var session = await _service.CloseAsync(
                user.Id,
                request.ClosingAmount,
                cancellationToken
            );

            return Ok(session);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // Obtener el usuario autenticado desde la cookie
    // --------------------------------------------------------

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
            Response.Cookies.Delete(
                CookieName,
                new CookieOptions
                {
                    Path = "/",
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Strict,
                    HttpOnly = true
                }
            );
        }

        return user;
    }
}
