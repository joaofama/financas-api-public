namespace Base.Domain.ReadModels.Usuarios
{
    /// <summary>
    /// Modelo de leitura para consultas de usuário.
    /// Infraestrutura retorna este modelo.
    /// Application transforma este modelo em Response.
    /// </summary>
    public class UsuarioReadModel
    {
        public Guid Uuid { get; set; }
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
