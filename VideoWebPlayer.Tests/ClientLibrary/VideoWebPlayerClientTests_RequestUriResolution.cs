using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using VideoWebPlayer.Client;
using VideoWebPlayer.Controllers.Models;
using Xunit;

namespace VideoWebPlayer.Tests.ClientLibrary;

/// <summary>
/// Request-URI resolution of <see cref="VideoWebPlayerClient"/> against an <see cref="HttpClient.BaseAddress"/>
/// that carries a path prefix — the PathBase the application runs under behind a reverse proxy on a
/// sub-path (e.g. <c>http://host/videoplayer/</c>, Issue #389). Every endpoint must resolve inside that
/// prefix: a path-absolute endpoint (<c>"/api/..."</c>) would replace the whole base path and land outside
/// the application.
/// </summary>
public sealed class VideoWebPlayerClientTests_RequestUriResolution
{
    private static readonly Uri BaseAddress = new("http://localhost/videoplayer/");

    [Fact]
    public async Task RequestSourceItems_ResolvesWithinBaseAddressPath()
    {
        var handler = new RequestUriRecordingHandler();
        var client = CreateClient(handler);

        await client.RequestSourceItems(42);

        var requestUri = Assert.Single(handler.RequestUris);
        Assert.Equal("/videoplayer/api/items", requestUri.AbsolutePath);
    }

    [Fact]
    public async Task RequestItemsAsync_ResolvesWithinBaseAddressPath()
    {
        var handler = new RequestUriRecordingHandler();
        var client = CreateClient(handler);

        await client.RequestItemsAsync("Breaking", cancellationToken: global::Xunit.TestContext.Current.CancellationToken);

        var requestUri = Assert.Single(handler.RequestUris);
        Assert.Equal("/videoplayer/api/items", requestUri.AbsolutePath);
    }

    [Fact]
    public async Task PathAbsoluteEndpoint_IsNormalizedToRelative()
    {
        var handler = new RequestUriRecordingHandler();
        var client = new EndpointProbeClient(CreateHttpClient(handler));

        await client.GetAsync<List<MediaEntryDto>>("/api/items");

        var requestUri = Assert.Single(handler.RequestUris);
        Assert.Equal("/videoplayer/api/items", requestUri.AbsolutePath);
    }

    private static VideoWebPlayerClient CreateClient(RequestUriRecordingHandler handler)
        => new(CreateHttpClient(handler), NullLogger<VideoWebPlayerClient>.Instance);

    private static HttpClient CreateHttpClient(RequestUriRecordingHandler handler)
        => new(handler) { BaseAddress = BaseAddress };

    /// <summary>
    /// Records the effectively resolved <see cref="HttpRequestMessage.RequestUri"/> of every request and
    /// answers with a configurable success response (an empty JSON array by default) — no server needed.
    /// </summary>
    private sealed class RequestUriRecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public RequestUriRecordingHandler(Func<HttpRequestMessage, HttpResponseMessage>? responder = null)
            => _responder = responder ?? DefaultResponse;

        /// <summary>The resolved request URIs, in the order the requests left the client.</summary>
        public List<Uri> RequestUris { get; } = [];

        /// <inheritdoc />
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri!);
            return Task.FromResult(_responder(request));
        }

        private static HttpResponseMessage DefaultResponse(HttpRequestMessage request)
            => new(HttpStatusCode.OK) { Content = new StringContent("[]", Encoding.UTF8, "application/json") };
    }

    /// <summary>
    /// Exposes the protected <see cref="VideoWebPlayerClient.HttpGetAsync{T}(string)"/> helper publicly, so a
    /// path-absolute endpoint string can be pushed through the real send pipeline (normalization proof).
    /// </summary>
    private sealed class EndpointProbeClient : VideoWebPlayerClient
    {
        public EndpointProbeClient(HttpClient httpClient)
            : base(httpClient, NullLogger<VideoWebPlayerClient>.Instance)
        {
        }

        /// <summary>Sends a GET to the raw <paramref name="endPoint"/> string, like the internal helpers do.</summary>
        /// <typeparam name="T">The type to deserialize the response body into.</typeparam>
        /// <param name="endPoint">The endpoint string to send verbatim.</param>
        /// <returns>The deserialized response body.</returns>
        public Task<T> GetAsync<T>(string endPoint) => HttpGetAsync<T>(endPoint);
    }
}
