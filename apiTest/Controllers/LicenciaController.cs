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
            return CryptographyUtils.CrearResultado(LicensingStatusResponse.From(snapshot));
        }
    }
}
