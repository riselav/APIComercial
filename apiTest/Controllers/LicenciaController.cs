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

        public LicenciaController(ILicenseGate gate)
        {
            _gate = gate;
        }

        [HttpPost("Estado")]
        public async Task<ResultadoAPI> Estado()
        {
            var snapshot = await _gate.GetAsync(cancellationToken: HttpContext.RequestAborted);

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
