using Microsoft.Extensions.Configuration;
using PrimePay.SDK;
using PrimePay.SDK.Services;

// In this namespace so AddPrimePay shows up wherever services are registered, with no extra using.
namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Registers the PrimePay services with dependency injection.
    /// </summary>
    public static class PrimePayServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all PrimePay services, reading BaseUrl and SecretKey from the "PrimePay" section of configuration.
        /// Accepts either the whole configuration or the PrimePay section itself.
        /// </summary>
        /// <example>
        /// builder.Services.AddPrimePay(builder.Configuration);
        /// // or
        /// builder.Services.AddPrimePay(builder.Configuration.GetSection("PrimePay"));
        /// </example>
        public static IServiceCollection AddPrimePay(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);

            // Whole configuration: use its "PrimePay" section. Already the section (or any section holding the
            // settings directly): use it as it is.
            var nested = configuration.GetSection("PrimePay");
            var section = nested.GetChildren().Any() ? nested : configuration;
            var path = section is IConfigurationSection s ? s.Path + ":" : "PrimePay:";

            try
            {
                return services.AddPrimePay(options =>
                {
                    options.BaseUrl = section["BaseUrl"] ?? string.Empty;
                    options.SecretKey = section["SecretKey"] ?? string.Empty;
                });
            }
            catch (ArgumentException ex)
            {
                // Say exactly which configuration key is missing, e.g. "PrimePay:BaseUrl".
                throw new ArgumentException($"{ex.Message} Set {path}{ex.ParamName} in configuration (appsettings.json, User Secrets or environment variables).", ex.ParamName, ex);
            }
        }

        /// <summary>
        /// Registers all PrimePay services, with the settings given in code.
        /// </summary>
        /// <example>
        /// builder.Services.AddPrimePay(o =>
        /// {
        ///     o.BaseUrl = "https://api.primepay.example/";
        ///     o.SecretKey = builder.Configuration["PrimePay:SecretKey"]!;
        /// });
        /// </example>
        public static IServiceCollection AddPrimePay(this IServiceCollection services, Action<PrimePayOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);

            var options = new PrimePayOptions();
            configure(options);

            // Fail at startup, not on the first payment, if a setting is missing.
            options.Validate();
            services.AddSingleton(options);

            // IHttpClientFactory pools connections and picks up DNS changes.
            services.AddHttpClient<IMobilePayments, MobilePayments>((http, sp) => new MobilePayments(http, sp.GetRequiredService<PrimePayOptions>()));
            services.AddHttpClient<IRefundPayments, RefundPayments>((http, sp) => new RefundPayments(http, sp.GetRequiredService<PrimePayOptions>()));
            services.AddHttpClient<ITransfers, Transfers>((http, sp) => new Transfers(http, sp.GetRequiredService<PrimePayOptions>()));
            services.AddHttpClient<IPayouts, Payouts>((http, sp) => new Payouts(http, sp.GetRequiredService<PrimePayOptions>()));
            services.AddHttpClient<IPaymentLink, PaymentLink>((http, sp) => new PaymentLink(http, sp.GetRequiredService<PrimePayOptions>()));
            services.AddHttpClient<ICheckoutSession, CheckoutSession>((http, sp) => new CheckoutSession(http, sp.GetRequiredService<PrimePayOptions>()));

            return services;
        }
    }
}
