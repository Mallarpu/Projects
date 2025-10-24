using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Crm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeController : ControllerBase
{
    [HttpGet]
    [Authorize]
    public IActionResult Get()
    {
        var email = User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        var tenantId = User.FindFirst("tenant_id")?.Value ?? string.Empty;
        var plan = User.FindFirst("plan")?.Value ?? string.Empty;
        return Ok(new { email, tenantId, plan });
    }
}
