namespace PrimePay.SDK
{
    /// <summary>
    /// Settings for connecting to the PrimePay API.
    /// </summary>
    public class PrimePayOptions
    {
        /// <summary>
        /// The PrimePay API base URL, for example https://api.primepay.example/. A path is kept,
        /// so https://host/gateway/ sends requests to https://host/gateway/v1/...
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Your PrimePay secret key. Keep it out of source control (use User Secrets,
        /// environment variables or a key vault).
        /// </summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>
        /// Throws if a required setting is missing or invalid.
        /// </summary>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(BaseUrl))
            {
                throw new ArgumentException("PrimePay BaseUrl is required.", nameof(BaseUrl));
            }

            if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            {
                throw new ArgumentException($"PrimePay BaseUrl must be an absolute http(s) URL, but was '{BaseUrl}'.", nameof(BaseUrl));
            }

            if (string.IsNullOrWhiteSpace(SecretKey))
            {
                throw new ArgumentException("PrimePay SecretKey is required.", nameof(SecretKey));
            }
        }
    }
}
