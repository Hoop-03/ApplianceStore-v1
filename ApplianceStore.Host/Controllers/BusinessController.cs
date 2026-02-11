using Microsoft.AspNetCore.Mvc;
using ApplianceStore.BL.Services;

namespace ApplianceStore.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessController : ControllerBase
{
    private readonly SellAppliance _sellService;

    public BusinessController(SellAppliance sellService)
    {
        _sellService = sellService;
    }

    [HttpPost("sell")]
    public async Task<IActionResult> Sell(string applianceId, string clientId)
    {
        if (!Guid.TryParse(applianceId, out var applianceGuid) || !Guid.TryParse(clientId, out var clientGuid))
            return BadRequest("Invalid applianceId or clientId format.");

        var result = await Task.Run(() => _sellService.Sell(applianceGuid, clientGuid));

        if (result == null)
            return NotFound("Appliance or Client not found.");

        return Ok(result);
    }
}