namespace Base.Application.Auth
{
    public class JwtTokenResult
    {
        public string AccessToken { get; init; } = default!;
        public int ExpiresIn { get; init; }
    }
}
