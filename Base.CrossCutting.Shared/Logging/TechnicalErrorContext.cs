using Base.CrossCutting.Shared.Logging;

public sealed class TechnicalErrorContext
{
    public string Application { get; init; } = default!;
    public string Environment { get; init; } = default!;    
    public string ExceptionMessage { get; init; } = default!;    
    public string FullException { get; init; } = default!;
    public string ExceptionType { get; init; } = default!;
    public string? TraceId { get; init; }
    public string? Path { get; init; }
    public string? HttpMethod { get; init; }
    public TechnicalErrorLevel Level { get; init; }
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
}
