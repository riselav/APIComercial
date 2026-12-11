using ApiLicencias.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        public LicenciaController(ILicenseGate gate, ILicenseTenantProvider tenantProvider)
        {
            _gate = gate;
            _tenantProvider = tenantProvider;
        }

        [HttpPost("Estado")]
        public async Task<ResultadoAPI> Estado()
        {
            var tenant = _tenantProvider.GetTenant(HttpContext);
            var snapshot = await _gate.GetAsync(tenant, cancellationToken: HttpContext.RequestAborted);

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
                supportUrl = snapshot.SupportUrl
            };

            return CryptographyUtils.CrearResultado(response);
        }
    }
}
