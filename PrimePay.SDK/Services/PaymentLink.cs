using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public class PaymentLink : HttpHandler, IPaymentLink
    {
        public PaymentLink(HttpClient httpClient, PrimePayOptions options) : base(httpClient, options)
        {
        }
        public Task<PaymentLinkDTO> CreatePaymentLink(PaymentLinkRequestDTO request, CancellationToken cancellation, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(request);
            return PostAsync<PaymentLinkDTO>("v1/payment-links", request, "create payment link", cancellation, idempotencyKey);
        }

        public Task<PaymentLinkDTO> CreateSubMerchantPaymentLink(string code, PaymentLinkRequestDTO request, CancellationToken cancellation, string? idempotencyKey = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code);
            ArgumentNullException.ThrowIfNull(request);
            return PostAsync<PaymentLinkDTO>($"v1/sub-merchants/{Uri.EscapeDataString(code)}/payment-links", request, "create sub-merchant payment link", cancellation, idempotencyKey);
        }

        public Task<PaymentLinkDTO> DeactivatePaymentLink(string id, CancellationToken cancellation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            return PostAsync<PaymentLinkDTO>($"v1/payment-links/{Uri.EscapeDataString(id)}/deactivate", null, "deactivate payment link", cancellation);
        }

        public Task<PaymentLinkDTO> GetPaymentLink(string id, CancellationToken cancellation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);

            return GetAsync<PaymentLinkDTO>(
                "v1/payment-links/" + Uri.EscapeDataString(id),
                "get payment link",
                cancellation);
        }

        public Task<PaymentLinkDTO> ReactivatePaymentLink(string id, CancellationToken cancellation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            return PostAsync<PaymentLinkDTO>($"v1/payment-links/{Uri.EscapeDataString(id)}/reactivate", null, "reactivate payment link", cancellation);
        }
    }
}
