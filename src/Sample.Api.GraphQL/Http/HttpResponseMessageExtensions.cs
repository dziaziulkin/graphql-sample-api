using System.Net;

namespace Sample.Api.GraphQL.Http;

internal static class HttpResponseMessageExtensions
{
    public static bool IsNotFound(this HttpResponseMessage response)
    {
        return response.StatusCode == HttpStatusCode.NotFound;
    }

    public static async Task<T?> EnsureSuccessAndReadAsync<T>(this HttpResponseMessage response, CancellationToken cancellationToken)
    {
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
    }
}
