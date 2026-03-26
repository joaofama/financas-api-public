using Base.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.Infrastructure.Persistence.Write.EF.Mappings
{
    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.ToTable("tb_categorias");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("categoria_id");

            builder.Property(x => x.Uuid)
                .HasColumnName("categoria_uuid")
                .IsRequired();

            builder.HasIndex(x => x.Uuid).IsUnique();

            builder.Property(x => x.Nome)
                .HasColumnName("categoria_nome")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Tipo)
                .HasColumnName("categoria_tipo")
                .HasMaxLength(1)
                .IsRequired();

            builder.Property(x => x.Icone)
                .HasColumnName("categoria_icone")
                .HasMaxLength(50);

            // Relacionamento com Usuário (Muitas Categorias para 1 Usuário)
            // Assumindo que você tem uma entidade Usuario, seria bom mapear:
            builder.Property(x => x.UsuarioId)
                .HasColumnName("usuario_id")
                .IsRequired();

            // ========================================================
            // AQUI ESTÁ A MÁGICA DO AUTORELACIONAMENTO (HIERARQUIA)
            // ========================================================
            builder.Property(x => x.CategoriaPaiId)
                .HasColumnName("categoria_pai_id");

            builder.HasOne(x => x.CategoriaPai)       // Uma categoria tem um Pai (opcional)
                   .WithMany(x => x.Subcategorias)    // Um Pai tem muitas Subcategorias
                   .HasForeignKey(x => x.CategoriaPaiId) // A chave estrangeira é essa coluna
                   .OnDelete(DeleteBehavior.Restrict);   // Se deletar o Pai, não deleta os filhos em cascata (segurança)
        }
    }
}