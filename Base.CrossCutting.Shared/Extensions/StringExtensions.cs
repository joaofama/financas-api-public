namespace Base.CrossCutting.Shared.Extensions;

public static class StringExtensions
{
    /// <summary>
    /// Corta uma string se ela for maior que o tamanho máximo permitido.
    /// Útil para evitar erros de "String or binary data would be truncated" no banco.
    /// </summary>
    public static string Truncate(this string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
            return value ?? string.Empty;

        return value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }
}