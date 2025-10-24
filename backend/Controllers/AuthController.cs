using Crm.Api.Auth;
using Crm.Api.Data;
using Crm.Api.Models;
using Crm.Api.Services;
using ITfoxtec.Identity.Saml2;
using ITfoxtec.Identity.Saml2.MvcCore;
using ITfoxtec.Identity.Saml2.Schemas;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Crm.Api.Controllers;

[ApiController]
[Route("auth")] 
public class AuthController : ControllerBase
{
    private readonly CrmDbContext _db;
    private readonly ITenantResolver _tenantResolver;
    private readonly ITfoxtecSaml2ConfigurationFactory _samlFactory;

    public AuthController(CrmDbContext db, ITenantResolver tenantResolver, ITfoxtecSaml2ConfigurationFactory samlFactory)
    {
        _db = db;
        _tenantResolver = tenantResolver;
        _samlFactory = samlFactory;
    }

    [HttpGet("login")] 
    public async Task<IActionResult> Login()
    {
        var httpTenant = await _tenantResolver.ResolveAsync(HttpContext);
        var tenant = await _db.Tenants.FindAsync(httpTenant.TenantId);
        if (tenant == null) return Unauthorized();

        var saml2Config = await _samlFactory.CreateAsync(tenant, HttpContext.RequestAborted);
        var binding = new Saml2RedirectBinding();
        var saml2AuthnRequest = new Saml2AuthnRequest(saml2Config)
        {
            ForceAuthn = false,
            NameIdPolicy = new NameIdPolicy { AllowCreate = true }
        };
        binding.Bind(saml2AuthnRequest);
        return binding.ToActionResult();
    }

    [HttpPost("acs")]
    public async Task<IActionResult> AssertionConsumerService()
    {
        var httpTenant = await _tenantResolver.ResolveAsync(HttpContext);
        var tenant = await _db.Tenants.FindAsync(httpTenant.TenantId);
        if (tenant == null) return Unauthorized();

        var saml2Config = await _samlFactory.CreateAsync(tenant, HttpContext.RequestAborted);
        var binding = new Saml2PostBinding();
        var saml2AuthnResponse = new Saml2AuthnResponse(saml2Config);
        var request = Request.ToGenericHttpRequest();
        binding.ReadSamlResponse(request, saml2AuthnResponse);

        var nameId = saml2AuthnResponse.NameId;
        var email = nameId?.ToString() ?? saml2AuthnResponse.ClaimsIdentity?.FindFirst(ClaimTypes.Email)?.Value;
        if (string.IsNullOrWhiteSpace(email)) return Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.TenantId == httpTenant.TenantId && u.Email == email);
        if (user == null)
        {
            user = new AppUser { Id = Guid.NewGuid(), TenantId = httpTenant.TenantId, Email = email };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, email),
            new Claim("tenant_id", httpTenant.TenantId.ToString()),
            new Claim("plan", httpTenant.Plan.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return Redirect("http://localhost:4200/");
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }
}
