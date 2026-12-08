using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrimePay.SDK.Services
{
    /// <summary>
    /// Shared HTTP plumbing for the PrimePay services: authentication, idempotency keys,
    /// JSON handling and error mapping.
    /// </summary>
    public abstract class HttpHandler
    {
        private readonly HttpClient _httpClient;
        private readonly Uri _baseUri;
        private readonly string _secretKey;

        protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        protected HttpHandler(HttpClient httpClient, PrimePayOptions options)
        {
            ArgumentNullException.ThrowIfNull(httpClient);
            ArgumentNullException.ThrowIfNull(options);
            options.Validate();

            _httpClient = httpClient;
            _secretKey = options.SecretKey;

            // Trailing slash so relative paths are appended to the base URL's path rather than replacing it.
            // The HttpClient itself is never changed (no BaseAddress or default headers), so one client can be
            // shared by several services, or by the rest of the developer's app.
            _baseUri = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        }

        // unwrapData: set to false when the response's "data" property is only one part of what you need
        // (e.g. { "data": [ ... ], "refundable": 10.00 }), so the whole body is deserialized instead.
        protected async Task<T> GetAsync<T>(string url, string description, CancellationToken cancellation, bool unwrapData = true)
        {
            using var request = CreateRequest(HttpMethod.Get, url);

            return await SendAsync<T>(request, description, unwrapData, cancellation).ConfigureAwait(false);
        }

        // idempotencyKey: pass a stable value (e.g. the order ID) so a retried request is not processed twice.
        // A new key is generated only when the caller does not supply one.
        protected async Task<T> PostAsync<T>(string url, object? body, string description, CancellationToken cancellation, string? idempotencyKey = null)
        {
            using var request = CreateRequest(HttpMethod.Post, url);

            // Actions like deactivate have no body, so only send one when there is something to send.
            if (body is not null)
            {
                // Web defaults give PrimePay the camelCase property names it expects.
                var jsonBody = JsonSerializer.Serialize(body, body.GetType(), JsonOptions);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }

            request.Headers.Add("Idempotency-Key", string.IsNullOrWhiteSpace(idempotencyKey) ? Guid.NewGuid().ToString() : idempotencyKey);
            // TODO: confirm with the PrimePay docs whether this header is required in addition to the Bearer token.
            // If it is not, remove it so the secret key is sent only once.
            request.Headers.Add("Secret-key", _secretKey);

            return await SendAsync<T>(request, description, unwrapData: true, cancellation).ConfigureAwait(false);
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string url)
        {
            var request = new HttpRequestMessage(method, new Uri(_baseUri, url));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _secretKey);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return request;
        }

        private async Task<T> SendAsync<T>(HttpRequestMessage request, string description, bool unwrapData, CancellationToken cancellation)
        {
            using var response = await _httpClient.SendAsync(request, cancellation).ConfigureAwait(false);
            var responseBody = await response.Content.ReadAsStringAsync(cancellation).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new PrimePayApiException(response.StatusCode, responseBody, JsonOptions);
            }

            // Accept either the bare value or one wrapped as { "data": { ... } } or { "data": [ ... ] }.
            using var doc = JsonDocument.Parse(responseBody);
            var payload = unwrapData
                && doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("data", out var data)
                && (data.ValueKind == JsonValueKind.Object || data.ValueKind == JsonValueKind.Array)
                ? data
                : doc.RootElement;

            return payload.Deserialize<T>(JsonOptions)
                ?? throw new JsonException($"PrimePay returned an empty {description} response.");
        }
    }
}
