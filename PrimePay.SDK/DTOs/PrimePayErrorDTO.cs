namespace PrimePay.SDK.DTOs
{
    // One error shape for callers, built from either PrimePay error format:
    public record PrimePayErrorDTO(
        string Code,
        string Message,
        Dictionary<string, string[]>? Errors = null,
        string? Reference = null,
        string? TraceId = null);
}
