using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class OpenCashSessionRequest
{
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal OpeningAmount { get; set; }
}
