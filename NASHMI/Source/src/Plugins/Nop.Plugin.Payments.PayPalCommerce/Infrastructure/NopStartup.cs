using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nop.Core.Infrastructure;
using Nop.Plugin.Payments.PayPalCommerce.Factories;
using Nop.Plugin.Payments.PayPalCommerce.Services;
using Nop.Web.Framework.Infrastructure.Extensions;

namespace Nop.Plugin.Payments.PayPalCommerce.Infrastructure;

/// <summary>
/// Represents the object for the configuring services on application startup
/// </summary>
public class NopStartup : INopStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(provider => new NashmiSandboxVault(
            provider.GetRequiredService<IWebHostEnvironment>().ContentRootPath));
        services.AddScoped(provider =>
        {
            if (!provider.GetRequiredService<IHostEnvironment>().IsDevelopment())
                return NashmiSandboxProfile.Load(false, _ => null);

            var vault = provider.GetRequiredService<NashmiSandboxVault>();
            if (OperatingSystem.IsWindows())
                return vault.TryRead(out var saved)
                    ? NashmiSandboxProfile.Load(true, Environment.GetEnvironmentVariable, saved)
                    : NashmiSandboxProfile.Load(false, _ => null);

            return NashmiSandboxProfile.Load(true, Environment.GetEnvironmentVariable);
        });
        services.AddHttpClient<OnboardingHttpClient>().WithProxy();
        services.AddHttpClient<PayPalCommerceHttpClient>()
            .RedactLoggedHeaders(_ => true)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddScoped<PayPalCommerceModelFactory>();
        services.AddScoped<PayPalCommerceServiceManager>();
        services.AddScoped<PayPalTokenService>();
    }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 2001;
}
