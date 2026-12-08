using System.Net;
using PrimePay.SDK;
using PrimePay.SDK.Services;

namespace PrimePay.Tests
{
    public class HttpHandlerTests
    {
        private static readonly PrimePayOptions Options = new()
        {
            BaseUrl = "https://api.primepay.test/",
            SecretKey = "sk_test_123"
        };

        [Fact]
        public async Task Response_wrapped_in_data_is_unwrapped()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "PAY-1", "status": "succeeded", "amount": 150.00 } }""");
            var payments = new MobilePayments(new HttpClient(handler), Options);

            var payment = await payments.GetPayment("PAY-1");

            Assert.Equal("PAY-1", payment.Reference);
            Assert.Equal(150.00m, payment.Amount);
            Assert.Equal("https://api.primepay.test/v1/payments/PAY-1", handler.LastRequest.Uri.AbsoluteUri);
        }

        [Fact]
        public async Task Operators_endpoint_has_no_v1_prefix()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": [] }""");
            var payments = new MobilePayments(new HttpClient(handler), Options);

            await payments.Operators("ZA");

            Assert.Equal("https://api.primepay.test/mobile-money/operators?country=ZA", handler.LastRequest.Uri.AbsoluteUri);
        }

        [Fact]
        public async Task Error_response_throws_PrimePayApiException_with_the_error_details()
        {
            var handler = new FakeHttpMessageHandler(
                """{ "error": { "code": "payment_not_found", "message": "No payment with that reference." } }""",
                HttpStatusCode.NotFound);
            var payments = new MobilePayments(new HttpClient(handler), Options);

            var ex = await Assert.ThrowsAsync<PrimePayApiException>(() => payments.GetPayment("missing"));

            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("payment_not_found", ex.Error.Code);
            Assert.Equal("No payment with that reference.", ex.Error.Message);
        }

        [Fact]
        public async Task One_HttpClient_can_be_shared_by_several_services()
        {
            // The services must not change the HttpClient (BaseAddress, default headers), or sharing it would fail.
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "X" } }""");
            var http = new HttpClient(handler);

            var payments = new MobilePayments(http, Options);
            await payments.GetPayment("PAY-1");
            var refunds = new RefundPayments(http, Options);
            await refunds.GetRefund("RF-1");

            Assert.Equal(2, handler.Requests.Count);
            Assert.Null(http.BaseAddress);
        }

        [Theory]
        [InlineData("", "sk_test_123")]
        [InlineData("not-a-url", "sk_test_123")]
        [InlineData("https://api.primepay.test/", "")]
        public void Missing_or_invalid_settings_are_rejected(string baseUrl, string secretKey)
        {
            var options = new PrimePayOptions { BaseUrl = baseUrl, SecretKey = secretKey };

            Assert.Throws<ArgumentException>(() => new MobilePayments(new HttpClient(), options));
        }
    }
}
