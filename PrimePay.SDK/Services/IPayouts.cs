using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public interface IPayouts
    {
        Task<MobileNumberAccountDTO> GetMobileNumber(UserAccountDTO accountDTO, CancellationToken ct = default);

        Task<BankResponceDTO> GetBanks(CancellationToken ct = default);

        Task<PayoutDTO> PayMobileMoney(PayMobileMoneyDTO dto, CancellationToken cancellation = default, string? idempotencyKey = null);

        Task<PayoutBankDTO> PayoutBanks(PayBankDTO dto, CancellationToken cancellation = default, string? idempotencyKey = null);

        Task<PayoutDTO> GetPayoutAsync(string reference, CancellationToken cancellation = default);
    }
}
