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

        // An amount of 0 refunds whatever is still refundable on the payment (a full refund, or the rest of a
        // partially refunded one). PrimePay itself requires an amount of at least 0.01, so the SDK looks up the
        // refundable amount first and sends that.
        public async Task<MobilePaymentDTO> RefundPayment(string reference, RefundRequestDTO refundRequest, CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);
            ArgumentNullException.ThrowIfNull(refundRequest);
            ArgumentOutOfRangeException.ThrowIfNegative(refundRequest.Amount);

            if (refundRequest.Amount == 0)
            {
                var refundable = await GetRefundable(reference, cancellation);
                if (refundable.Refundable <= 0)
                {
                    throw new InvalidOperationException($"Payment {reference} has nothing left to refund.");
                }

                // Copy with the refundable amount; the caller's object is left unchanged.
                refundRequest = refundRequest with { Amount = refundable.Refundable };
            }

            string url =$"v1/payments/{Uri.EscapeDataString(reference)}/refunds";

            // Pass the object, not a pre-serialized string: PostAsync serializes the body itself,
            // so a string would be sent as a quoted JSON string instead of { "amount": ..., "reason": ... }.
            return await PostAsync<MobilePaymentDTO>(url, refundRequest, "refund payment", cancellation, idempotencyKey);
        }
    }
}
