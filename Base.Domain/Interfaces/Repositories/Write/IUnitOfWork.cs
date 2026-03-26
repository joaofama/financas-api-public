namespace Base.Domain.Interfaces.Repositories.Write
{
    /// <summary>
    /// Unidade de trabalho utilizada para coordenar transações na camada de escrita.
    /// Interface definida no Domain para que o domínio possa orquestrar commits sem conhecer a infra.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Inicia uma transação explícita.
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// Salva todas as alterações realizadas no contexto e confirma a transação.
        /// </summary>
        Task CommitAsync();

        /// <summary>
        /// Reverte todas as alterações realizadas durante a transação.
        /// </summary>
        Task RollbackAsync();
    }
}
