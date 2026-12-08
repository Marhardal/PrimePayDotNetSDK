using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrimePay.SDK.DTOs
{
    // The checkout sessions endpoint uses snake_case, so names that differ from camelCase are set explicitly.
    public record CheckoutSessionRequestDTO
    {
        public decimal Amount { get; init; }
        // Nullable so a missing value is left out of the request (WhenWritingNull) rather than hiding a null.
        public string? Currency { get; init; }
        public string? Reference { get; init; }
        public string? Description { get; init; }

        [JsonPropertyName("return_url")]
        public string? ReturnUrl { get; init; }

        [JsonPropertyName("cancel_url")]
        public string? CancelUrl { get; init; }

        public CheckoutCustomerDTO? Customer { get; init; }

        [JsonPropertyName("line_items")]
        public List<CheckoutLineItemDTO>? LineItems { get; init; }

        public Dictionary<string, string>? Metadata { get; init; }
    }

    public record CheckoutCustomerDTO
    {
        [JsonPropertyName("first_name")]
        public string? FirstName { get; init; }

        [JsonPropertyName("last_name")]
        public string? LastName { get; init; }

        public string? Email { get; init; }
        public string? Phone { get; init; }
    }

    public record CheckoutLineItemDTO
    {
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int Quantity { get; init; }

        [JsonPropertyName("unit_amount")]
        public decimal UnitAmount { get; init; }
    }

    public record CheckoutSessionDTO
    {
        public Guid Id { get; init; }
        public string? Object { get; init; }
        public string Url { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;

        [JsonPropertyName("livemode")]
        public bool LiveMode { get; init; }

        public decimal Amount { get; init; }
        public string Currency { get; init; } = string.Empty;
        public string? Reference { get; init; }
        public string? Description { get; init; }
        public CheckoutCustomerDTO? Customer { get; init; }

        [JsonPropertyName("line_items")]
        public List<CheckoutLineItemDTO>? LineItems { get; init; }

        public Dictionary<string, string>? Metadata { get; init; }

        [JsonPropertyName("sub_merchant_account_code")]
        public string? SubMerchantAccountCode { get; init; }

        [JsonPropertyName("return_url")]
        public string? ReturnUrl { get; init; }

        [JsonPropertyName("cancel_url")]
        public string? CancelUrl { get; init; }

        // Shape not known yet (null until the session is paid), so keep the raw JSON.
        public JsonElement? Payment { get; init; }

        [JsonPropertyName("created_at")]
        public DateTimeOffset CreatedAt { get; init; }

        [JsonPropertyName("expires_at")]
        public DateTimeOffset? ExpiresAt { get; init; }

        [JsonPropertyName("completed_at")]
        public DateTimeOffset? CompletedAt { get; init; }
    }
}
