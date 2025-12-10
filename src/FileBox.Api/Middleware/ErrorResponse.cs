namespace FileBox.Api.Middleware;

/// <summary>
/// Represents a standardized error response returned by the API when ac exception occurs
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Gets or sets the human-readable error message describing what went wrong
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the HTTP status code associated with this error
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Gets or sets the unique correlation ID for client-side errors with server-side logs
    /// </summary>
    public string CorrelationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC timestamp when the error occurred
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Gets or sets optional detailed error information
    /// </summary>
    public string? Details { get; set; }
}