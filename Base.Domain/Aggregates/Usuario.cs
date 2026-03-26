using Base.Domain.Core;
using Base.Domain.Exceptions;
using Base.Domain.ValueObjects;

namespace Base.Domain.Aggregates;

public class Usuario : AggregateRoot
{
    public string Nome { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Senha { get; private set; } = null!;
    public decimal SaldoInicial { get; private set; }
    public DateTime DataCadastro { get; private set; }
    public bool Ativo { get; private set; }
    public string? FotoPerfil { get; private set; }

    protected Usuario() { } // EF

    public Usuario(string nome, string email, string senhaCriptografada)
    {
        ValidarNome(nome);

        Nome = nome.Trim();
        Email = email;
        Senha = senhaCriptografada;
        SaldoInicial = 0;
        DataCadastro = DateTime.UtcNow;
        Ativo = true;
    }

    public void AtualizarPerfil(string nome, string email, decimal saldoInicial)
    {
        ValidarNome(nome);
        Nome = nome.Trim();
        Email = email;
        SaldoInicial = saldoInicial;
    }

    public void AtualizarSenha(string senhaCriptografada)
    {
        if (string.IsNullOrWhiteSpace(senhaCriptografada))
            throw new DomainException("Senha inválida.");

        Senha = senhaCriptografada;
    }

    public void Ativar() => Ativo = true;
    public void Desativar() => Ativo = false;

    public void AtualizarFotoPerfil(string nomeArquivo)
    {
        if (string.IsNullOrWhiteSpace(nomeArquivo))
            throw new DomainException("Nome da foto inválido.");

        FotoPerfil = nomeArquivo;
    }


    private void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome é obrigatório.");

        if (nome.Length < 2)
            throw new DomainException("Nome muito curto.");
    }
}
