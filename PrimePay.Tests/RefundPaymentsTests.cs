using System.Text.Json;
using PrimePay.SDK;
using PrimePay.SDK.Services;

namespace PrimePay.Tests
{
    public class RefundPaymentsTests
    {
        private static readonly PrimePayOptions Options = new()
        {
            BaseUrl = "https://api.primepay.test/gateway",
            SecretKey = "sk_test_123"
        };

        [Fact]
        public async Task RefundPayment_with_amount_zero_requests_a_full_refund()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1", "status": "pending" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            var refund = await refunds.RefundPayment("PAY-1");

            Assert.Equal("RF-1", refund.Reference);
            using var body = JsonDocument.Parse(handler.LastRequest.Body!);
            Assert.Equal(0m, body.RootElement.GetProperty("amount").GetDecimal());
        }

        [Fact]
        public async Task RefundPayment_posts_to_the_payment_refunds_url_and_keeps_the_base_path()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY/1", 50m, "Damaged item");

            Assert.Equal(HttpMethod.Post, handler.LastRequest.Method);
            Assert.Equal("https://api.primepay.test/gateway/v1/payments/PAY%2F1/refunds", handler.LastRequest.Uri.AbsoluteUri);
            Assert.Equal("Bearer sk_test_123", handler.LastRequest.Authorization);
        }

        [Fact]
        public async Task RefundPayment_uses_the_callers_idempotency_key()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY-1", idempotencyKey: "order-1042-refund");
            await refunds.RefundPayment("PAY-1", idempotencyKey: "order-1042-refund");

            // A retry with the same key must send the same key, so PrimePay refunds only once.
            Assert.All(handler.Requests, r => Assert.Equal("order-1042-refund", r.IdempotencyKey));
        }

        [Fact]
        public async Task RefundPayment_generates_a_key_when_none_is_given()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY-1");

            Assert.False(string.IsNullOrWhiteSpace(handler.LastRequest.IdempotencyKey));
        }

        [Fact]
        public async Task GetRefundable_reads_the_refundable_amount_and_refund_list()
        {
            var handler = new FakeHttpMessageHandler("""
                { "data": [ { "reference": "RF-1", "status": "succeeded", "amount": 25 } ], "refundable": 75.5 }
                """);
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            var refundable = await refunds.GetRefundable("PAY-1");

            Assert.Equal(75.5m, refundable.Refundable);
            Assert.Equal("RF-1", Assert.Single(refundable.Data).Reference);
        }

        [Fact]
        public async Task RefundPayment_rejects_an_empty_reference()
        {
            var refunds = new RefundPayments(new HttpClient(new FakeHttpMessageHandler("{}")), Options);

            await Assert.ThrowsAsync<ArgumentException>(() => refunds.RefundPayment(" "));
        }
    }
}
