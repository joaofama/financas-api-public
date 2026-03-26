namespace Base.Domain.Interfaces.Storage
{
    public interface IUsuarioFotoStorage
    {
        Task<string> SalvarAsync(
            Guid usuarioUuid,
            Stream conteudo,
            string extensao
        );
    }
}
