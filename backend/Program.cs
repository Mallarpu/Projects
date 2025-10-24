using Crm.Api.Data;
using Crm.Api.Services;
using Crm.Api.Auth;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database and multi-tenancy
builder.Services.AddMultiTenancy();
builder.Services.AddDbContext<CrmDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddSamlAuth(builder.Configuration);

// Auth policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PlusOnly", policy => policy.RequireAssertion(ctx =>
    {
        var plan = ctx.User.FindFirst("plan")?.Value;
        return string.Equals(plan, "Plus", StringComparison.OrdinalIgnoreCase);
    }));
});

// CORS for Angular dev
builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowCredentials().WithOrigins(
            "http://localhost:4200"));
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Default");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseMultiTenancy();

app.MapControllers();

// Dev seed (best-effort)
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<CrmDbContext>();
        await db.Database.EnsureCreatedAsync();
        if (!db.Tenants.Any())
        {
            db.Tenants.AddRange(
                new Crm.Api.Models.Tenant
                {
                    Id = Guid.NewGuid(),
                    Name = "Acme Basic",
                    Domain = "acme.local",
                    Plan = Crm.Api.Models.SubscriptionPlan.Basic
                },
                new Crm.Api.Models.Tenant
                {
                    Id = Guid.NewGuid(),
                    Name = "Globex Plus",
                    Domain = "globex.local",
                    Plan = Crm.Api.Models.SubscriptionPlan.Plus
                }
            );
            await db.SaveChangesAsync();
        }
    }
    catch { /* ignore errors in dev seed */ }
}

app.Run();
