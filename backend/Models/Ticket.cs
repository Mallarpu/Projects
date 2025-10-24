namespace Crm.Api.Models;

public class Ticket
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Status { get; set; }
    public string? Priority { get; set; }
}
