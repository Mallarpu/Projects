namespace Crm.Api.Models;

public class Lead
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? Status { get; set; }
}
