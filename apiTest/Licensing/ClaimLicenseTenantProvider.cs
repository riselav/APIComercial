using System.Security.Claims;
using ApiLicencias.AspNetCore;

namespace Voalaft.API.Licensing;

/// <summary>
/// Resuelve el tenant de licenciamiento desde la identidad autenticada.
/// El claim <c>tenant_id</c> se emite al iniciar sesion y no se toma de
/// encabezados enviados por el navegador.
/// </summary>
public sealed class ClaimLicenseTenantProvider : ILicenseTenantProvider
{
    public const string TenantClaimType = "tenant_id";

    public string? GetTenant(HttpContext context)
    {
        var value = context.User?.FindFirst(TenantClaimType)?.Value;
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
