using System.Text.Json;
using PrimePay.SDK;
using PrimePay.SDK.DTOs;
using PrimePay.SDK.Services;

namespace PrimePay.Tests
{
    public class TransfersTests
    {
        private static readonly PrimePayOptions Options = new()
        {
            BaseUrl = "https://api.primepay.test/",
            SecretKey = "sk_test_123"
        };

        [Theory]
        [InlineData(recipientType.own_Account, "own_account")]
        [InlineData(recipientType.other_Account, "other_account")]
        public async Task TransferPayment_sends_recipientType_as_text(recipientType recipient, string expected)
        {
            // PrimePay rejects a number here ("could not be converted to System.String").
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "TR-1" } }""");
            var transfers = new Transfers(new HttpClient(handler), Options);

            await transfers.TransferPayment(new TransferDTO(100m, "MWK", "ACC-1", recipient, "Test"));

            using var body = JsonDocument.Parse(handler.LastRequest.Body!);
            Assert.Equal(expected, body.RootElement.GetProperty("recipientType").GetString());
            Assert.Equal("https://api.primepay.test/v1/transfers/merchant-account", handler.LastRequest.Uri.AbsoluteUri);
        }

        [Fact]
        public void recipientType_reads_the_text_form_back()
        {
            var value = JsonSerializer.Deserialize<recipientType>("\"other_account\"");

            Assert.Equal(recipientType.other_Account, value);
        }
    }
}
