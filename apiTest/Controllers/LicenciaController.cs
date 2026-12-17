using System.Security.Claims;
using ApiLicencias.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Voalaft.API.Utils;

namespace Voalaft.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class LicenciaController : ControllerBase
    {
        private readonly ILicenseGate _gate;
        private readonly ILicenseTenantProvider _tenantProvider;
        private readonly IOptions<ApiLicenciasOptions> _options;

        public LicenciaController(
            ILicenseGate gate,
            ILicenseTenantProvider tenantProvider,
            IOptions<ApiLicenciasOptions> options)
        {
            _gate = gate;
            _tenantProvider = tenantProvider;
            _options = options;
        }

        [HttpPost("Estado")]
        public async Task<ResultadoAPI> Estado()
        {
            var tenant = _tenantProvider.GetTenant(HttpContext);

            // La identidad se toma del token autenticado, nunca del cuerpo.
            var externalUserId = User.FindFirst("sub")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("email")?.Value;

            var snapshot = await _gate.GetAsync(
                tenant,
                externalUserId,
                HttpContext.RequestAborted);

            var response = new
            {
                allowed = snapshot.Allowed,
                reasonCode = snapshot.ReasonCode,
                message = snapshot.Message,
                severity = snapshot.Severity.ToString(),
                expiresAt = snapshot.ExpiresAt,
                graceUntil = snapshot.GraceUntil,
                features = snapshot.Features
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .ToArray(),
                checkedAt = snapshot.CheckedAt,
                source = snapshot.Source.ToString(),
                supportUrl = snapshot.SupportUrl,
                enforced = _options.Value.Enforce
            };

            return CryptographyUtils.CrearResultado(response);
        }
    }
}
