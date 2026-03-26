namespace Base.Application.Auth
{
    public interface IJwtTokenGenerator
    {
        JwtTokenResult GenerateToken(Guid uuid, string nome);
    }
}
