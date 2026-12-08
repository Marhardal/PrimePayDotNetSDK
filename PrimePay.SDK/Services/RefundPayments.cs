using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public class RefundPayments : HttpHandler, IRefundPayments
    {
        public RefundPayments(HttpClient httpClient, PrimePayOptions options) : base(httpClient, options)
        {
        }

        public async Task<MobilePaymentDTO> GetRefund(string reference, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            return await GetAsync<MobilePaymentDTO>(
                "v1/refunds/" + Uri.EscapeDataString(reference),
                "get refund",
                cancellation);
        }

        public async Task<RefundableDTO> GetRefundable(string reference, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            // The response is { "data": [ ...refunds ], "refundable": ... }, so keep the whole body
            // instead of letting HttpHandler pull out only the "data" array.
            return await GetAsync<RefundableDTO>(
                "v1/payments/" + Uri.EscapeDataString(reference) + "/refunds",
                "get refundable",
                cancellation,
                unwrapData: false);
        }

        // An amount of 0 asks PrimePay for a full refund.
        public async Task<MobilePaymentDTO> RefundPayment(string reference, decimal amount = 0, string reason = "", CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            string url =$"v1/payments/{Uri.EscapeDataString(reference)}/refunds";

            // Pass the object, not a pre-serialized string: PostAsync serializes the body itself,
            // so a string would be sent as a quoted JSON string instead of { "amount": ..., "reason": ... }.
            return await PostAsync<MobilePaymentDTO>(url, new { amount, reason }, "refund payment", cancellation, idempotencyKey);
        }
    }
}
