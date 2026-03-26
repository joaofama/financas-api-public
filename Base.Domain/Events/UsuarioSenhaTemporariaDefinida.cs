namespace Base.Domain.Events;

// Todo mundo (Application e Infrastructure) consegue ver o que está aqui.
public record UsuarioSenhaTemporariaDefinida(
    string Email,
    string Nome,
    string SenhaTemporaria);