namespace Base.CrossCutting.Shared.Errors;

public sealed class ErrorResponse
{
    public bool Success { get; init; } = false;
    public int Status { get; init; }
    public string Message { get; init; } = default!;
    public IEnumerable<ErrorDetail>? Errors { get; init; }
    public string TraceId { get; init; } = default!;
}
