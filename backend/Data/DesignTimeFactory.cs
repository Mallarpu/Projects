using Crm.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Crm.Api.Data;

public class DesignTimeFactory : IDesignTimeDbContextFactory<CrmDbContext>
{
    public CrmDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CrmDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=CrmDb;User Id=sa;Password=Your_strong_password123!;TrustServerCertificate=True;");
        var tenantContext = new TenantContext { TenantId = Guid.Empty, Plan = Crm.Api.Models.SubscriptionPlan.Basic };
        return new CrmDbContext(optionsBuilder.Options, tenantContext);
    }
}
