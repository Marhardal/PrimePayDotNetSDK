using System.Text.Json;
using PrimePay.SDK;
using PrimePay.SDK.DTOs;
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
        public async Task RefundPayment_with_amount_zero_refunds_the_refundable_amount()
        {
            // PrimePay rejects amount 0 (minimum 0.01), so a full refund looks up what is refundable and sends that.
            var handler = new FakeHttpMessageHandler(
                """{ "data": [], "refundable": 150.00 }""",
                """{ "data": { "reference": "RF-1", "status": "pending" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            var refund = await refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = 0m });

            Assert.Equal("RF-1", refund.Reference);
            Assert.Equal(2, handler.Requests.Count);
            Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
            Assert.Equal("https://api.primepay.test/gateway/v1/payments/PAY-1/refunds", handler.Requests[0].Uri.AbsoluteUri);
            using var body = JsonDocument.Parse(handler.LastRequest.Body!);
            Assert.Equal(150.00m, body.RootElement.GetProperty("amount").GetDecimal());
        }

        [Fact]
        public async Task RefundPayment_with_amount_zero_refunds_only_what_is_left_after_a_partial_refund()
        {
            var handler = new FakeHttpMessageHandler(
                """{ "data": [ { "reference": "RF-1", "status": "succeeded", "amount": 50 } ], "refundable": 100.00 }""",
                """{ "data": { "reference": "RF-2", "status": "pending" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            var request = new RefundRequestDTO { Amount = 0m };
            await refunds.RefundPayment("PAY-1", request);

            Assert.Equal(0m, request.Amount); // the caller's object is not changed
            using var body = JsonDocument.Parse(handler.LastRequest.Body!);
            Assert.Equal(100.00m, body.RootElement.GetProperty("amount").GetDecimal());
        }

        [Fact]
        public async Task RefundPayment_with_amount_zero_fails_when_nothing_is_left_to_refund()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": [], "refundable": 0 }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await Assert.ThrowsAsync<InvalidOperationException>(() => refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = 0m }));

            // Only the lookup was made; no refund request reached PrimePay.
            Assert.Equal(HttpMethod.Get, Assert.Single(handler.Requests).Method);
        }

        [Fact]
        public async Task RefundPayment_with_a_specific_amount_sends_it_without_a_lookup()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = 25.50m });

            var request = Assert.Single(handler.Requests);
            using var body = JsonDocument.Parse(request.Body!);
            Assert.Equal(25.50m, body.RootElement.GetProperty("amount").GetDecimal());
        }

        [Fact]
        public async Task RefundPayment_rejects_a_negative_amount()
        {
            var refunds = new RefundPayments(new HttpClient(new FakeHttpMessageHandler("{}")), Options);

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = -5m }));
        }

        [Fact]
        public async Task RefundPayment_posts_to_the_payment_refunds_url_and_keeps_the_base_path()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY/1", new RefundRequestDTO { Amount = 50m, Reason = "Damaged item" });

            Assert.Equal(HttpMethod.Post, handler.LastRequest.Method);
            Assert.Equal("https://api.primepay.test/gateway/v1/payments/PAY%2F1/refunds", handler.LastRequest.Uri.AbsoluteUri);
            Assert.Equal("Bearer sk_test_123", handler.LastRequest.Authorization);
        }

        [Fact]
        public async Task RefundPayment_uses_the_callers_idempotency_key()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = 50m }, idempotencyKey: "order-1042-refund");
            await refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = 50m }, idempotencyKey: "order-1042-refund");

            // A retry with the same key must send the same key, so PrimePay refunds only once.
            Assert.All(handler.Requests, r => Assert.Equal("order-1042-refund", r.IdempotencyKey));
        }

        [Fact]
        public async Task RefundPayment_generates_a_key_when_none_is_given()
        {
            var handler = new FakeHttpMessageHandler("""{ "data": { "reference": "RF-1" } }""");
            var refunds = new RefundPayments(new HttpClient(handler), Options);

            await refunds.RefundPayment("PAY-1", new RefundRequestDTO { Amount = 50m });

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

            await Assert.ThrowsAsync<ArgumentException>(() => refunds.RefundPayment(" ", new RefundRequestDTO { Amount = 10m }));
        }
    }
}
