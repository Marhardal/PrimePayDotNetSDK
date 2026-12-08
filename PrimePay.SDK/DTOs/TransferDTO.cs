namespace PrimePay.SDK.DTOs
{
    public record AccountDTO(
        string AccountCode,
        string AccountName,
        string MerchantName,
        string RecipientType,
        string? Provider,
        string? Phone,
        string? BankName,
        string? AccountLast4
        );

    public record WalletDTO(
        string Phone,
        string Name,
        bool CanReceive
        );

    public record TransferDTO(
        string Amount,
        string Currency,
        string AccountCode,
        string? Description
        );

    public record TransferToWalletDTO(
        string Amount,
        string Currency,
        string Phone,
        string? Description
        );
}
