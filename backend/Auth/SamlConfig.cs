using Crm.Api.Data;
using Crm.Api.Models;
using ITfoxtec.Identity.Saml2;
using ITfoxtec.Identity.Saml2.Schemas.Metadata;
using ITfoxtec.Identity.Saml2.Util;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace Crm.Api.Auth;

public static class SamlExtensions
{
    public static IServiceCollection AddSamlAuth(this IServiceCollection services, IConfiguration config)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            // Challenge is initiated manually via the SAML controller
        })
        .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
        {
            options.SlidingExpiration = true;
        });

        services.AddSingleton<ITfoxtecSaml2ConfigurationFactory, TfoxtecSaml2ConfigurationFactory>();
        return services;
    }
}

public interface ITfoxtecSaml2ConfigurationFactory
{
    Task<Saml2Configuration> CreateAsync(Tenant tenant, CancellationToken cancellationToken);
}

public class TfoxtecSaml2ConfigurationFactory : ITfoxtecSaml2ConfigurationFactory
{
    private readonly IConfiguration _config;

    public TfoxtecSaml2ConfigurationFactory(IConfiguration config)
    {
        _config = config;
    }

    public async Task<Saml2Configuration> CreateAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        // Load IdP metadata if provided; otherwise, build from fields
        var samlConfig = new Saml2Configuration
        {
            Issuer = _config["Saml:Issuer"],
        };

        if (!string.IsNullOrWhiteSpace(tenant.IdpMetadataUrl))
        {
            var entityDescriptor = new EntityDescriptor();
            await entityDescriptor.ReadIdPSsoDescriptorFromUrlAsync(null!, new Uri(tenant.IdpMetadataUrl), CancellationToken.None);
            if (entityDescriptor.IdPSsoDescriptor != null)
            {
                samlConfig.SingleSignOnDestination = entityDescriptor.IdPSsoDescriptor.SingleSignOnServices?.FirstOrDefault()?.Location;
                samlConfig.SingleLogoutDestination = entityDescriptor.IdPSsoDescriptor.SingleLogoutServices?.FirstOrDefault()?.Location;
                var cert = entityDescriptor.IdPSsoDescriptor.SigningCertificates?.FirstOrDefault();
                if (cert != null)
                {
                    samlConfig.SignatureValidationCertificates.Add(cert);
                }
            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(tenant.IdpSingleSignOnServiceUrl))
            {
                samlConfig.SingleSignOnDestination = new Uri(tenant.IdpSingleSignOnServiceUrl);
            }
            if (!string.IsNullOrWhiteSpace(tenant.IdpSingleLogoutServiceUrl))
            {
                samlConfig.SingleLogoutDestination = new Uri(tenant.IdpSingleLogoutServiceUrl);
            }
            if (!string.IsNullOrWhiteSpace(tenant.IdpCertificate))
            {
                var cert = CertificateUtil.Load(tenant.IdpCertificate);
                samlConfig.SignatureValidationCertificates.Add(cert);
            }
        }

        return samlConfig;
    }
}
