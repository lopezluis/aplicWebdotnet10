using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private const string CookieName = "comercio_session";

    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.LoginAsync(
            request,
            cancellationToken
        );

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Usuario o contraseña incorrectos."
            });
        }

        // Puede inicilizarse Secure con Request.IsHttps así:
        // Secure = Request.IsHttps,
        Response.Cookies.Append(
            CookieName,
            result.Value.Token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                IsEssential = true,
                MaxAge = TimeSpan.FromDays(3650)
            }
        );

        return Ok(result.Value.User);
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(
        CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue(
            CookieName,
            out string? token))
        {
            return Unauthorized();
        }

        var user = await _service.GetSessionUserAsync(
            token,
            cancellationToken
        );

        if (user is null)
        {
            Response.Cookies.Delete(CookieName);

            return Unauthorized();
        }

        return Ok(user);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        if (Request.Cookies.TryGetValue(
            CookieName,
            out string? token))
        {
            await _service.LogoutAsync(
                token,
                cancellationToken
            );
        }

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

        return NoContent();
    }
}
