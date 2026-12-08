using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public interface IRefundPayments
    {
        /// <summary>
        /// Refunds a payment. Pass an amount for a partial refund, or 0 to refund everything still refundable.
        /// </summary>
        /// <exception cref="InvalidOperationException">The amount is 0 and the payment has nothing left to refund.</exception>
        Task<MobilePaymentDTO> RefundPayment(string reference,RefundRequestDTO refundRequest, CancellationToken cancellation = default, string? idempotencyKey = null);

        Task<MobilePaymentDTO> GetRefund(string reference, CancellationToken cancellation = default);

        Task<RefundableDTO> GetRefundable(string reference, CancellationToken cancellation = default);
    }
}
