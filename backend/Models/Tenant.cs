namespace Crm.Api.Models;

public enum SubscriptionPlan
{
    Basic = 0,
    Plus = 1,
}

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty; // e.g., acme.local
    public SubscriptionPlan Plan { get; set; }

    // SAML settings per tenant
    public string? IdpMetadataUrl { get; set; }
    public string? IdpEntityId { get; set; }
    public string? IdpSingleSignOnServiceUrl { get; set; }
    public string? IdpSingleLogoutServiceUrl { get; set; }
    public string? IdpCertificate { get; set; } // PEM
}
