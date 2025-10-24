using Crm.Api.Data;
using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Services;

public class TenantContext : ITenantContext
{
    public Guid TenantId { get; init; }
    public SubscriptionPlan Plan { get; init; }
}

public interface ITenantResolver
{
    Task<TenantContext> ResolveAsync(HttpContext httpContext, CancellationToken cancellationToken = default);
}

public class TenantResolver : ITenantResolver
{
    private readonly CrmDbContext _db;
    private readonly ILogger<TenantResolver> _logger;

    public TenantResolver(CrmDbContext db, ILogger<TenantResolver> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<TenantContext> ResolveAsync(HttpContext httpContext, CancellationToken cancellationToken = default)
    {
        // Resolve by hostname subdomain or header `X-Tenant-Domain`
        var host = httpContext.Request.Headers["X-Tenant-Domain"].FirstOrDefault() ?? httpContext.Request.Host.Host;
        if (string.IsNullOrWhiteSpace(host)) throw new InvalidOperationException("Cannot determine tenant domain.");

        var tenant = await _db.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Domain == host, cancellationToken);
        if (tenant == null) throw new UnauthorizedAccessException("Unknown tenant.");

        return new TenantContext
        {
            TenantId = tenant.Id,
            Plan = tenant.Plan
        };
    }
}

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantResolver resolver, IServiceProvider sp)
    {
        // Create a scoped TenantContext for this request
        var db = sp.GetRequiredService<CrmDbContext>();
        var tenantContext = await resolver.ResolveAsync(context);
        context.Items[nameof(ITenantContext)] = tenantContext;
        await _next(context);
    }
}

public static class TenantServiceCollectionExtensions
{
    public static IServiceCollection AddMultiTenancy(this IServiceCollection services)
    {
        services.AddScoped<ITenantResolver, TenantResolver>();
        // ITenantContext is resolved from HttpContext.Items via factory
        services.AddScoped<ITenantContext>(sp =>
        {
            var http = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
            if (http?.Items.TryGetValue(nameof(ITenantContext), out var value) == true && value is ITenantContext tc)
            {
                return tc;
            }
            // Default context for out-of-request scenarios (e.g., migrations)
            return new TenantContext { TenantId = Guid.Empty, Plan = SubscriptionPlan.Basic };
        });
        services.AddHttpContextAccessor();
        return services;
    }

    public static IApplicationBuilder UseMultiTenancy(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TenantMiddleware>();
    }
}
