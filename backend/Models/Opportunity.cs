namespace Crm.Api.Models;

public class Opportunity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Stage { get; set; }
}
