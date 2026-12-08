using PrimePay.SDK.DTOs;

namespace PrimePay.SDK.Services
{
    public class MobilePayments : HttpHandler, IMobilePayments
    {
        public MobilePayments(HttpClient httpClient, PrimePayOptions options) : base(httpClient, options)
        {
        }

        public async Task<MobilePaymentDTO> GetMobilePayments(MobilePaymentRequestDTO requestDTO, CancellationToken cancellation = default, string? idempotencyKey = null)
        {
            ArgumentNullException.ThrowIfNull(requestDTO);

            return await PostAsync<MobilePaymentDTO>("v1/payments/mobile-money", requestDTO, "Get Mobile Payments", cancellation, idempotencyKey);
        }

        public async Task<MobilePaymentDTO> GetPayment(string refID, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(refID);

            return await GetAsync<MobilePaymentDTO>("v1/payments/" + Uri.EscapeDataString(refID), "Get Payments", cancellation);
        }

        public async Task<MobilePaymentDTO> GetPaymentByOrderID(string OrderID, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(OrderID);

            // TODO: confirm the response shape. If PrimePay returns a list here ({ "data": [ ... ] }),
            // change the return type to List<MobilePaymentDTO>.
            return await GetAsync<MobilePaymentDTO>("v1/payments?merchantOrderID=" + Uri.EscapeDataString(OrderID), "Get Payment by OrderID", cancellation);
        }

        public async Task<List<OperatorDTO>> Operators(string country, CancellationToken cancellation = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(country);

            return await GetAsync<List<OperatorDTO>>("mobile-money/operators?country=" + Uri.EscapeDataString(country), "Get Mobile Operators.", cancellation);
        }
    }
}
