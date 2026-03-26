using Base.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.Infrastructure.Persistence.Write.EF.Mappings
{
    public class OrcamentoConfiguration
        : IEntityTypeConfiguration<Orcamento>
    {
        public void Configure(EntityTypeBuilder<Orcamento> builder)
        {
            builder.ToTable("tb_orcamentos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("orcamento_id");

            builder.Property(x => x.Uuid)
                .HasColumnName("orcamento_uuid")
                .IsRequired();

            builder.Property(x => x.UsuarioId)
                .HasColumnName("usuario_id")
                .IsRequired();

            builder.Property(x => x.CategoriaId)
                .HasColumnName("categoria_id")
                .IsRequired();

            builder.Property(x => x.Ano)
                .HasColumnName("orcamento_ano")
                .IsRequired();

            builder.Property(x => x.Mes)
                .HasColumnName("orcamento_mes")
                .IsRequired();

            builder.Property(x => x.Tipo)
                .HasColumnName("orcamento_tipo")
                .IsRequired();            

            builder.Property(x => x.Valor)
                .HasColumnName("orcamento_valor")
                .HasPrecision(18, 2)
                .IsRequired();
        }
    }
}

