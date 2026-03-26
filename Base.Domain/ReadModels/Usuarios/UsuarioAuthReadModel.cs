namespace Base.Domain.ReadModels.Usuarios
{
    public class UsuarioAuthReadModel
    {
        public Guid Uuid { get; set; }
        public string Nome { get; set; } = default!;
        public string Senha { get; set; } = default!;        

    }
}
