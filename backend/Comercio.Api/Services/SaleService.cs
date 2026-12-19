using Comercio.Api.Interfaces;
using Comercio.Api.Models.Requests;
using Comercio.Api.Repositories;

namespace Comercio.Api.Services;

public sealed class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICashSessionRepository _cashSessionRepository;
    private readonly IArcaConfigurationRepository _arcaConfigurationRepository;

    public SaleService(
        ISaleRepository saleRepository,
        ICashSessionRepository cashSessionRepository,
        IArcaConfigurationRepository arcaConfigurationRepository)
    {
        _saleRepository = saleRepository;
        _cashSessionRepository = cashSessionRepository;
        _arcaConfigurationRepository = arcaConfigurationRepository;
    }

    public async Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            throw new ArgumentException(
                "El usuario no es válido."
            );
        }

        if (request.Items.Count == 0)
        {
            throw new ArgumentException(
                "La venta debe contener al menos un producto."
            );
        }

        // 1. Comprobar que exista una sesión de caja abierta.

        var cashSession = await _cashSessionRepository.GetCurrentAsync(
            cancellationToken
        );

        if (cashSession is null)
        {
            throw new InvalidOperationException(
                "No se puede confirmar la venta porque no existe " +
                "una sesión de caja abierta."
            );
        }

        // 2. Determinar el tipo de comprobante.

        short invoiceType = GetInvoiceType(
            request.CustomerTaxCondition
        );

        // 3. Obtener la configuración ARCA correspondiente.

        var arcaConfiguration =
        await _arcaConfigurationRepository.GetActiveByInvoiceTypeAsync(
            invoiceType,
            cancellationToken
        );

        if (arcaConfiguration is null)
        {
            throw new InvalidOperationException(
                $"No existe una configuración ARCA activa para el " +
                $"tipo de comprobante {invoiceType}. " +
                "Configure el ambiente, CUIT y punto de venta antes " +
                "de confirmar ventas."
            );
        }

        // 4. Crear la venta y registrar pagos y movimientos de stock.

        return await _saleRepository.CreateAsync(
            request,
            userId,
            cashSession.Id,
            arcaConfiguration.InvoiceType,
            arcaConfiguration.PointOfSale,
            cancellationToken
        );
    }

    private static short GetInvoiceType(string? customerTaxCondition)
    {
        string condition = customerTaxCondition?
        .Trim()
        .ToUpperInvariant()
        .Replace(" ", "_")
        .Replace("-", "_")
        ?? string.Empty;

        return condition switch
        {
            "RESPONSABLE_INSCRIPTO" => 1,

            "RI" => 1,

            "MONOTRIBUTISTA" => 6,

            "CONSUMIDOR_FINAL" => 6,

            "EXENTO" => 6,

            "NO_RESPONSABLE" => 6,

            "" => 6,

            _ => throw new ArgumentException(
                "La condición fiscal del cliente no es válida: " +
                customerTaxCondition
            )
        };
    }
}
