using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public class CheckoutSession : HttpHandler, ICheckoutSession
    {
        public CheckoutSession(HttpClient httpClient, PrimePayOptions options) : base(httpClient, options)
        {
        }
        public Task<CheckoutSessionDTO> CreateCheckoutSession(CheckoutSessionRequestDTO request, CancellationToken cancellation, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(request);
            return PostAsync<CheckoutSessionDTO>("v1/checkout/sessions", request, "create checkout session", cancellation, idempotencyKey);
        }

        public Task<CheckoutSessionDTO> GetCheckoutSession(string id, CancellationToken cancellation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            return GetAsync<CheckoutSessionDTO>(
                "v1/checkout/sessions/" + Uri.EscapeDataString(id),
                "get checkout session",
                cancellation);
        }
        public Task<CheckoutSessionDTO> CancelCheckoutSession(string id, CancellationToken cancellation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            return PostAsync<CheckoutSessionDTO>(
                "v1/checkout/sessions/" + Uri.EscapeDataString(id) + "/expire",
                null,
                "cancel checkout session",
                cancellation);
        }
    }
}
