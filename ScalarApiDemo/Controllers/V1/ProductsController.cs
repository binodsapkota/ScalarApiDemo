// Controllers/v1/ProductsController.cs
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace OpenApi31Demo.Controllers.v1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new[] { "Laptop", "Phone", "Tablet" });
    }
}
