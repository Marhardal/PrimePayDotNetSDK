using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public interface IPaymentLink
    {
        Task<PaymentLinkDTO> CreatePaymentLink(PaymentLinkRequestDTO request, CancellationToken cancellation, string? idempotencyKey = null);

        Task<PaymentLinkDTO> CreateSubMerchantPaymentLink(string code, PaymentLinkRequestDTO request, CancellationToken cancellation, string? idempotencyKey = null);

        Task<PaymentLinkDTO> GetPaymentLink(string id, CancellationToken cancellation);

        Task<PaymentLinkDTO> DeactivatePaymentLink(string id, CancellationToken cancellation);

        Task<PaymentLinkDTO> ReactivatePaymentLink(string id, CancellationToken cancellation);
    }
}
