using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public interface ITransfers
    {
        Task<AccountDTO> GetMerchantAccount(string accountCode, CancellationToken cancellation = default);

        Task<WalletDTO> GetWallet(string phone, CancellationToken cancellation = default);

        Task<MobilePaymentDTO> TransferPayment(TransferDTO transfer, CancellationToken cancellation = default, string? idempotencyKey = null);

        Task<MobilePaymentDTO> TransferPaymentToWallet(TransferToWalletDTO transfer, CancellationToken cancellation = default, string? idempotencyKey = null);

        Task<MobilePaymentDTO> GetTransfer(string reference, CancellationToken cancellation = default);
    }
}
