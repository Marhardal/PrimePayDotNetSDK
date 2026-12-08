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
        /// Registers all PrimePay services, reading PrimePay:BaseUrl and PrimePay:SecretKey from configuration.
        /// </summary>
        /// <example>
        /// builder.Services.AddPrimePay(builder.Configuration);
        /// </example>
        public static IServiceCollection AddPrimePay(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);

            return services.AddPrimePay(options =>
            {
                options.BaseUrl = configuration["PrimePay:BaseUrl"] ?? string.Empty;
                options.SecretKey = configuration["PrimePay:SecretKey"] ?? string.Empty;
            });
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
