using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PrimePay.SDK.Services;

namespace PrimePay.Tests
{
    public class AddPrimePayTests
    {
        [Fact]
        public void AddPrimePay_registers_all_six_services()
        {
            var services = new ServiceCollection();
            services.AddPrimePay(o =>
            {
                o.BaseUrl = "https://api.primepay.test/";
                o.SecretKey = "sk_test_123";
            });

            using var provider = services.BuildServiceProvider();

            Assert.IsType<MobilePayments>(provider.GetRequiredService<IMobilePayments>());
            Assert.IsType<RefundPayments>(provider.GetRequiredService<IRefundPayments>());
            Assert.IsType<Transfers>(provider.GetRequiredService<ITransfers>());
            Assert.IsType<Payouts>(provider.GetRequiredService<IPayouts>());
            Assert.IsType<PaymentLink>(provider.GetRequiredService<IPaymentLink>());
            Assert.IsType<CheckoutSession>(provider.GetRequiredService<ICheckoutSession>());
        }

        [Fact]
        public void AddPrimePay_reads_the_PrimePay_section_of_configuration()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["PrimePay:BaseUrl"] = "https://api.primepay.test/",
                    ["PrimePay:SecretKey"] = "sk_test_123"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddPrimePay(configuration);

            using var provider = services.BuildServiceProvider();
            Assert.NotNull(provider.GetRequiredService<IRefundPayments>());
        }

        [Fact]
        public void AddPrimePay_also_accepts_the_PrimePay_section_itself()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["PrimePay:BaseUrl"] = "https://api.primepay.test/",
                    ["PrimePay:SecretKey"] = "sk_test_123"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddPrimePay(configuration.GetSection("PrimePay"));

            using var provider = services.BuildServiceProvider();
            Assert.NotNull(provider.GetRequiredService<IMobilePayments>());
        }

        [Fact]
        public void AddPrimePay_names_the_missing_configuration_key()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["PrimePay:SecretKey"] = "sk_test_123" })
                .Build();

            var ex = Assert.Throws<ArgumentException>(() => new ServiceCollection().AddPrimePay(configuration));

            Assert.Contains("PrimePay:BaseUrl", ex.Message);
        }

        [Fact]
        public void AddPrimePay_fails_at_startup_when_the_secret_key_is_missing()
        {
            var services = new ServiceCollection();

            Assert.Throws<ArgumentException>(() => services.AddPrimePay(o => o.BaseUrl = "https://api.primepay.test/"));
        }
    }
}
