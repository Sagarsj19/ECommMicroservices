using Microsoft.AspNetCore.Mvc;

namespace Shipment.Controllers;

[ApiController]
[Route("api/shipment")]
public class ShipmenetController : ControllerBase
{
    [HttpPost]
    public IActionResult Ship()
    {
        return Ok("Your order shiped");
    }
}
