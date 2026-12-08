using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public class Payouts : HttpHandler, IPayouts
    {
        public Payouts(HttpClient httpClient, PrimePayOptions options) : base(httpClient, options)
        {
        }

        public Task<BankResponceDTO> GetBanks(CancellationToken ct = default)
        {
            // TODO: confirm the response shape. BankResponceDTO expects { "banks": [ ... ] }.
            // If PrimePay returns { "data": [ ... ] }, change the return type to List<BankDTO>.
            return GetAsync<BankResponceDTO>(
                "v1/payouts/banks",
                "Get Banks",
                ct);
        }

        public Task<MobileNumberAccountDTO> GetMobileNumber(UserAccountDTO accountDTO, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(accountDTO);

            return GetAsync<MobileNumberAccountDTO>(
                "v1/payouts/mobile-money/recipient?phone=" + Uri.EscapeDataString(accountDTO.Phone) + "&provider=" + Uri.EscapeDataString(accountDTO.Provider),
                "mobile number account",
                ct);
        }

        public Task<PayoutDTO> GetPayoutAsync(string reference, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reference);

            return GetAsync<PayoutDTO>(
                "v1/payouts/" + Uri.EscapeDataString(reference),
                "get payout",
                cancellation);
        }

        public Task<PayoutDTO> PayMobileMoney(PayMobileMoneyDTO dto, CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(dto);

            return PostAsync<PayoutDTO>("v1/payouts/mobile-money", dto, "pay mobile money", cancellation, idempotencyKey);
        }

        // Returns PayoutBankDTO (the payout result), not PayBankDTO (the request).
        public async Task<PayoutBankDTO> PayoutBanks(PayBankDTO dTO, CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(dTO);

            return await PostAsync<PayoutBankDTO>("v1/payouts/bank", dTO, "pay bank money", cancellation, idempotencyKey);
        }
    }
}
