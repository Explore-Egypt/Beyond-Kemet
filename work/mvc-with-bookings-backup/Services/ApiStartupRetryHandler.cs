namespace ExploreEgypt.Mvc.Services;

/// <summary>Retries safe API reads briefly while the API is starting.</summary>
public sealed class ApiStartupRetryHandler : DelegatingHandler
{
    private const int MaximumAttempts = 8;

    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await base.SendAsync(CloneRequest(request), cancellationToken);
            }
            catch (HttpRequestException) when (attempt < MaximumAttempts)
            {
                var delayMilliseconds = Math.Min(attempt * 500, 2_000);
                await Task.Delay(delayMilliseconds, cancellationToken);
            }
        }
    }

    private static HttpRequestMessage CloneRequest(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy
        };

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return clone;
    }
}
