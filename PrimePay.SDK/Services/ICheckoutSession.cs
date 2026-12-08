using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public interface ICheckoutSession
    {
        Task<CheckoutSessionDTO> CreateCheckoutSession(CheckoutSessionRequestDTO request, CancellationToken cancellation, string? idempotencyKey = null);

        Task<CheckoutSessionDTO> GetCheckoutSession(string id, CancellationToken cancellation);

        Task<CheckoutSessionDTO> CancelCheckoutSession(string id, CancellationToken cancellation);
    }
}
