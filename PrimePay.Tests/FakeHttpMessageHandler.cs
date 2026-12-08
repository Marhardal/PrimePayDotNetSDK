using System.Net;
using System.Text;

namespace PrimePay.Tests
{
    /// <summary>
    /// Stands in for the PrimePay API: records every request and answers with canned responses.
    /// </summary>
    public sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Queue<(HttpStatusCode Status, string Body)> _responses = new();
        private (HttpStatusCode Status, string Body) _last;

        public FakeHttpMessageHandler(string responseBody, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            _last = (statusCode, responseBody);
        }

        /// <summary>
        /// Answers each request with the next body in order (all 200 OK); the last one repeats after that.
        /// </summary>
        public FakeHttpMessageHandler(params string[] responseBodies)
        {
            foreach (var body in responseBodies)
            {
                _responses.Enqueue((HttpStatusCode.OK, body));
            }

            _last = (HttpStatusCode.OK, responseBodies[^1]);
        }

        public List<RecordedRequest> Requests { get; } = new();

        public RecordedRequest LastRequest => Requests[^1];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add(new RecordedRequest(
                request.Method,
                request.RequestUri!,
                request.Headers.Authorization?.ToString(),
                request.Headers.TryGetValues("Idempotency-Key", out var keys) ? keys.Single() : null,
                body));

            var (status, responseBody) = _responses.Count > 0 ? _responses.Dequeue() : _last;
            return new HttpResponseMessage(status)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            };
        }
    }

    public sealed record RecordedRequest(HttpMethod Method, Uri Uri, string? Authorization, string? IdempotencyKey, string? Body);
}
