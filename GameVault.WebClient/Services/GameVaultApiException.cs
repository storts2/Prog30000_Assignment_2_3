using System.Net;

namespace GameVault.WebClient.Services;

public sealed class GameVaultApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public GameVaultApiException(HttpStatusCode statusCode)
        : base($"GameVault API returned {(int)statusCode}.")
    {
        StatusCode = statusCode;
    }
}
