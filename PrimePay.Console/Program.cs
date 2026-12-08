// Sample: using the PrimePay SDK from a plain console app (no dependency injection).
//
// Set these before running (PowerShell):
//   $env:PRIMEPAY_BASE_URL   = "https://your-primepay-api-url/"
//   $env:PRIMEPAY_SECRET_KEY = "sk_test_..."
//
// Then: dotnet run --project PrimePay.Console -- <payment reference>

using PrimePay.SDK;
using PrimePay.SDK.Services;

var options = new PrimePayOptions
{
    BaseUrl = Environment.GetEnvironmentVariable("PRIMEPAY_BASE_URL") ?? string.Empty,
    SecretKey = Environment.GetEnvironmentVariable("PRIMEPAY_SECRET_KEY") ?? string.Empty
};

try
{
    options.Validate();
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Configuration problem: {ex.Message}");
    Console.WriteLine("Set PRIMEPAY_BASE_URL and PRIMEPAY_SECRET_KEY, then run again.");
    return 1;
}

// One HttpClient for the life of the app, shared by every service.
using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
var payments = new MobilePayments(http, options);
var refunds = new RefundPayments(http, options);

var reference = args.Length > 0 ? args[0] : null;
if (reference is null)
{
    Console.WriteLine("Usage: dotnet run --project PrimePay.Console -- <payment reference>");
    return 1;
}

try
{
    var payment = await payments.GetPayment(reference);
    Console.WriteLine($"Payment {payment.Reference}: {payment.Status}, {payment.Amount} {payment.Currency}");

    var refundable = await refunds.GetRefundable(reference);
    Console.WriteLine($"Refundable: {refundable.Refundable} {payment.Currency} ({refundable.Data.Count} refund(s) so far)");

    // To refund in full, pass 0 as the amount and a stable idempotency key:
    // var refund = await refunds.RefundPayment(reference, amount: 0m, reason: "Customer request",
    //     idempotencyKey: $"refund-{reference}");

    return 0;
}
catch (PrimePayApiException ex)
{
    Console.WriteLine($"PrimePay returned {(int?)ex.StatusCode}: {ex.Error.Code} - {ex.Error.Message}");
    return 1;
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Could not reach PrimePay: {ex.Message}");
    return 1;
}
catch (TaskCanceledException)
{
    Console.WriteLine("PrimePay did not respond in time.");
    return 1;
}
