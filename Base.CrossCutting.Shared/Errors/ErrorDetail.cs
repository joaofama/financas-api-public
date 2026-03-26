namespace Base.CrossCutting.Shared.Errors;

public sealed class ErrorDetail
{
    public string Field { get; init; } = default!;
    public string Message { get; init; } = default!;
}
