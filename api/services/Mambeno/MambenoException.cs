using System.Net;

namespace api.Services.Mambeno;

public class MambenoException(
    HttpStatusCode statusCode,
    string message,
    string? errorCode = null,
    Exception? innerException = null) : Exception(message, innerException)
{
    /// <summary>Statuskoden, appen svarer med (se GlobalExceptionHandler).</summary>
    public HttpStatusCode StatusCode { get; } = statusCode;

    /// <summary>WordPress' fejlkode, fx "rest_post_invalid_id" eller "rest_post_invalid_page_number".</summary>
    public string? ErrorCode { get; } = errorCode;
}
