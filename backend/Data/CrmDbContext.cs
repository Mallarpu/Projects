using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Data;

public class CrmDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;

    public CrmDbContext(DbContextOptions<CrmDbContext> options, ITenantContext tenantContext) : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Multi-tenant global query filters
        modelBuilder.Entity<Customer>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        modelBuilder.Entity<Lead>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        modelBuilder.Entity<Opportunity>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        modelBuilder.Entity<Ticket>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        modelBuilder.Entity<AppUser>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);

        modelBuilder.Entity<Tenant>().HasIndex(t => t.Domain).IsUnique();

        // Simple constraints
        modelBuilder.Entity<Customer>().Property(e => e.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Lead>().Property(e => e.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Opportunity>().Property(e => e.Title).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Ticket>().Property(e => e.Subject).HasMaxLength(200).IsRequired();
    }
}

public interface ITenantContext
{
    Guid TenantId { get; }
    SubscriptionPlan Plan { get; }
}
