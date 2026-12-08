namespace PrimePay.SDK.DTOs
{
    public record PaymentLinkItemDTO(string Name, decimal UnitAmount, int Quantity);

    public record PaymentLinkRequestDTO(
    string Name,
    decimal Amount,
    string Description,
    string? Usage = null,
    string? ExpiresIn = null,
    bool? CollectName = null,
    bool? CollectEmail = null,
    string? RedirectUrl = null);

    public record PaymentLinkDTO(
    Guid Id,
    string Url,
    string Code,
    string Status,
    bool LiveMode,
    string Name,
    string? Description,
    decimal Amount,
    string Currency,
    List<PaymentLinkItemDTO>? Items,
    string? Usage,
    int TimesPaid,
    bool CollectName,
    bool CollectEmail,
    string? RedirectUrl,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
    string? SubMerchantAccountCode,
    string? SubMerchantName);
}
