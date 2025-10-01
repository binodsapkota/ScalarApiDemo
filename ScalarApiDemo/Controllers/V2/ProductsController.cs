// Controllers/v2/ProductsController.cs
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace OpenApi31Demo.Controllers.v2;

[ApiController]
[ApiVersion(2.0)]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var products = new[]
        {
            new { Name = "Laptop", Price = 1200 },
            new { Name = "Phone", Price = 800 },
            new { Name = "Tablet", Price = 450 }
        };

        return Ok(products);
    }
}
