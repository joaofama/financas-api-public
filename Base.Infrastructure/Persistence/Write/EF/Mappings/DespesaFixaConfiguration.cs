using Base.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.Infrastructure.Persistence.Write.EF.Configurations
{
    public class DespesaFixaConfiguration
        : IEntityTypeConfiguration<DespesaFixa>
    {
        public void Configure(EntityTypeBuilder<DespesaFixa> builder)
        {
            builder.ToTable("tb_despesas_fixas");

            // PK
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("despesa_fixa_id")
                .ValueGeneratedOnAdd();

            // UUID
            builder.Property(x => x.Uuid)
                .HasColumnName("despesa_fixa_uuid")
                .IsRequired();

            builder.HasIndex(x => x.Uuid)
                .IsUnique();

            // FKs
            builder.Property(x => x.UsuarioId)
                .HasColumnName("usuario_id")
                .IsRequired();

            builder.Property(x => x.CategoriaId)
                .HasColumnName("categoria_id")
                .IsRequired();

            // Campos de negócio
            builder.Property(x => x.Valor)
                .HasColumnName("valor")
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DiaVencimento)
                .HasColumnName("dia_vencimento")
                .IsRequired();

            builder.Property(x => x.DataCriacao)
                .HasColumnName("data_criacao")
                .IsRequired();

            // Relacionamentos (somente FK, sem navegação)
            builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
