namespace PrimePay.SDK.DTOs
{
    public record MobilePaymentDTO
    {
        public string Reference { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public string Currency { get; init; } = string.Empty;
        public string MerchantOrderId { get; init; } = string.Empty;
        public string? Type { get; init; }
        public decimal? Levy { get; init; }
        public string? FailureCode { get; init; }
        public string? MerchantReference { get; init; }
        public string? Description { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public string? SubMerchantAccountCode { get; init; }
        public string? SubMerchantName { get; init; }
        public decimal? AggregatorFee { get; init; }
        public decimal? Fee { get; init; }
        public DateTimeOffset? CompletedAt { get; init; }
        public AccountDTO? Recipient { get; init; }
        public string? ProviderReference { get; init; }
    }

    public record MobilePaymentRequestDTO(
    decimal Amount,
    string Currency,
    string CustomerPhone,
    string Provider,
    string MerchantOrderId,
    string? Description = null,
    string? Email = null,
    string? FirstName = null,
    string? LastName = null,
    string? CallbackUrl = null,
    Dictionary<string, string>? Metadata = null);

    public record RefundableDTO
    {
        public List<MobilePaymentDTO> Data { get; init; } = new();

        public decimal Refundable { get; init; }
    }

    public record RefundRequestDTO
    {
        public required decimal Amount { get; init; } 
        public string? Reason { get; init;}
    }
}