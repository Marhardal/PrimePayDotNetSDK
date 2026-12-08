using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public interface IRefundPayments
    {
        Task<MobilePaymentDTO> RefundPayment(string reference, decimal amount = 0m, string reason = "", CancellationToken cancellation = default, string? idempotencyKey = null);

        Task<MobilePaymentDTO> GetRefund(string reference, CancellationToken cancellation = default);

        Task<RefundableDTO> GetRefundable(string reference, CancellationToken cancellation = default);
    }
}
