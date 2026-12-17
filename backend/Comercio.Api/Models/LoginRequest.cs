using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models;

public sealed class LoginRequest
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Password { get; set; } = string.Empty;
}
