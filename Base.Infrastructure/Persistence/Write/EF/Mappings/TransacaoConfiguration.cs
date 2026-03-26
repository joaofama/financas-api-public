using Base.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.Infrastructure.Persistence.Write.EF.Mappings
{
    public class TransacaoConfiguration : IEntityTypeConfiguration<Transacao>
    {
        public void Configure(EntityTypeBuilder<Transacao> builder)
        {
            builder.ToTable("tb_transacoes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("transacao_id");

            builder.Property(x => x.Uuid)
                .HasColumnName("transacao_uuid")
                .IsRequired();

            builder.Property(x => x.Valor)
                .HasColumnName("transacao_valor")
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Data)
                .HasColumnName("transacao_data")
                .IsRequired();

            builder.Property(x => x.Tipo)
                .HasColumnName("transacao_tipo")
                .HasMaxLength(1)
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnName("transacao_descricao")
                .HasMaxLength(255);

            builder.Property(x => x.CategoriaId)
                .HasColumnName("categoria_id");

            builder.Property(x => x.UsuarioId)
                .HasColumnName("usuario_id");
        }
    }
}



