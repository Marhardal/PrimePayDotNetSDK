# PrimePay.SDK

.NET SDK for the PrimePay payment gateway. Targets .NET 8 and newer.

It covers mobile money payments, refunds, transfers, payouts, payment links and checkout sessions.

## Install

```
dotnet add package PrimePay.SDK
```

## ASP.NET Core

Add your settings to configuration (keep the secret key in User Secrets or environment variables, not in `appsettings.json`):

```json
{
  "PrimePay": {
    "BaseUrl": "https://api.primepay.example/",
    "SecretKey": "sk_test_..."
  }
}
```

Register the services:

```csharp
builder.Services.AddPrimePay(builder.Configuration);
```

Then inject the service you need:

```csharp
app.MapPost("/refund/{reference}", async (string reference, IRefundPayments refunds, CancellationToken ct) =>
{
    // An amount of 0 refunds the full payment.
    var refund = await refunds.RefundPayment(reference, amount: 0m, reason: "Customer request", ct,
        idempotencyKey: $"refund-{reference}");
    return Results.Ok(refund);
});
```

## Without dependency injection

```csharp
var options = new PrimePayOptions
{
    BaseUrl = "https://api.primepay.example/",
    SecretKey = Environment.GetEnvironmentVariable("PRIMEPAY_SECRET_KEY")!
};

// Reuse one HttpClient for the life of your app; it can be shared by all the services.
var http = new HttpClient();
var payments = new MobilePayments(http, options);

var payment = await payments.GetPayment("PAY_REFERENCE");
```

## Services

| Interface | Class | What it does |
|---|---|---|
| `IMobilePayments` | `MobilePayments` | Create a mobile money payment, get a payment, list operators |
| `IRefundPayments` | `RefundPayments` | Refund a payment (0 = full refund), get a refund, get the refundable amount |
| `ITransfers` | `Transfers` | Transfer to a merchant account or wallet, look up recipients |
| `IPayouts` | `Payouts` | Pay out to mobile money or a bank, list banks |
| `IPaymentLink` | `PaymentLink` | Create, get, deactivate and reactivate payment links |
| `ICheckoutSession` | `CheckoutSession` | Create, get and cancel checkout sessions |

## Idempotency

Every method that creates something accepts an optional `idempotencyKey`. Pass a value that stays the same
when you retry (for example your order ID), so PrimePay doesn't process a retried request twice. If you
leave it out, a new key is generated for each call.

## Errors

When PrimePay returns an error, the SDK throws `PrimePayApiException`:

```csharp
try
{
    await payments.GetPayment("PAY_REFERENCE");
}
catch (PrimePayApiException ex)
{
    Console.WriteLine($"{(int?)ex.StatusCode} {ex.Error.Code}: {ex.Error.Message}");
}
```

Network failures and timeouts surface as `HttpRequestException` and `TaskCanceledException`. If one happens
while creating a payment, payout, refund or transfer, check its status before retrying.
