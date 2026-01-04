using Microsoft.AspNetCore.Mvc;

namespace ShoppingCart.Controllers;

[ApiController]
[Route("api/cart")]
public class ShoppingCartController : ControllerBase
{
    [HttpPost]
    public IActionResult Cart()
    {
        return Ok("Your cart");
    }
}
