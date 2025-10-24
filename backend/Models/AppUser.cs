namespace Crm.Api.Models;

public class AppUser
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}
