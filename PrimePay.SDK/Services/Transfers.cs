using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public class Transfers : HttpHandler, ITransfers
    {
        public Transfers(HttpClient httpClient, PrimePayOptions options) : base(httpClient, options)
        {
        }

        public Task<AccountDTO> GetMerchantAccount(string accountCode, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(accountCode);

            return GetAsync<AccountDTO>(
                "v1/transfers/merchant-account/recipient?accountCode=" + Uri.EscapeDataString(accountCode),
                "merchant account",
                cancellation);
        }

        public Task<WalletDTO> GetWallet(string phone, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);

            return GetAsync<WalletDTO>(
                "v1/transfers/wallet/recipient?phone=" + Uri.EscapeDataString(phone),
                "wallet recipient",
                cancellation);
        }

        public Task<MobilePaymentDTO> GetTransfer(string reference, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            return GetAsync<MobilePaymentDTO>(
                "v1/transfers/" + Uri.EscapeDataString(reference),
                "transfer",
                cancellation);
        }

        public Task<MobilePaymentDTO> TransferPayment(TransferDTO transfer, CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(transfer);

            // var dto = new(
            //     amount = transfer.Amount,
            //     currency = transfer.Currency,
            //     accountCode = transfer.AccountCode,
            //     recipientType = transfer.RecipientType.ToString(),
            //     description = transfer.Description);

            return PostAsync<MobilePaymentDTO>("v1/transfers/merchant-account", transfer, "merchant transfer", cancellation, idempotencyKey);
        }

        public Task<MobilePaymentDTO> TransferPaymentToWallet(TransferToWalletDTO transfer, CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(transfer);

            return PostAsync<MobilePaymentDTO>("v1/transfers/wallet", transfer, "wallet transfer", cancellation, idempotencyKey);
        }
    }
}
