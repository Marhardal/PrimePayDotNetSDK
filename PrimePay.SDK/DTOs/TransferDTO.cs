using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PrimePay.SDK.Serialization;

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
        decimal Amount,
        string Currency,
        string AccountCode,
        recipientType RecipientType,
        string? Description
        );

    // PrimePay expects text ("own_account" / "other_account"), not the number .NET sends for an enum by default.
    [JsonConverter(typeof(SnakeCaseEnumConverter<recipientType>))]
    public enum recipientType
    {
        [Display(Name = "Own Account")]
        own_Account,
        [Display(Name = "Other Account")]
        other_Account,
    }

    public record TransferToWalletDTO(
        decimal Amount,
        string Currency,
        string Phone,
        string? Description
        );
}
