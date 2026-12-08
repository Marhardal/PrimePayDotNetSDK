namespace PrimePay.SDK.DTOs
{
    public record UserAccountDTO(string Provider, string Phone);

    public record MobileNumberAccountDTO(UserAccountDTO recipient, string Name);

    public record BankDTO(string Code, string Name);

    public record BankResponceDTO(List<BankDTO> Banks);

    public record PayMobileMoneyDTO(string Amount, string Currency, string Provider, string Phone, string? RecipientName, string? reference, string? Description);

    public record PayBankDTO(string Amount, string Currency, string BankCode, string AccountNumber, string AccountName, string? RecipientName, string? reference, string? Description);

    public record PayoutDTO
    {
        public string Reference { get; init; } = string.Empty;
        public string? Type { get; init; }
        public string Status { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public decimal? Fee { get; init; }
        public decimal? Levy { get; init; }
        public string Currency { get; init; } = string.Empty;
        public string? MerchantReference { get; init; }
        public string? Description { get; init; }
        public UserAccountDTO? Recipient { get; init; }
        public string? ProviderReference { get; init; }
        public string? FailureCode { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? CompletedAt { get; init; }
    }

    public record PayoutBankDTO
    {
        public string Reference { get; init; } = string.Empty;
        public string? Type { get; init; }
        public string Status { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public decimal? Fee { get; init; }
        public decimal? Levy { get; init; }
        public string Currency { get; init; } = string.Empty;
        public string? MerchantReference { get; init; }
        public string? Description { get; init; }
        public AccountDTO? Recipient { get; init; }
        public string? ProviderReference { get; init; }
        public string? FailureCode { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? CompletedAt { get; init; }
    }
}
