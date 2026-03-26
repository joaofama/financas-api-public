using Base.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.Infrastructure.Persistence.Write.EF.Mappings
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("tb_usuarios");

            // PK
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("usuario_id");

            builder.Property(x => x.Uuid)
                .HasColumnName("usuario_uuid")
                .IsRequired();

            builder.HasIndex(x => x.Uuid).IsUnique();

            builder.Property(x => x.Nome)
                .HasColumnName("usuario_nome")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasColumnName("usuario_email")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Senha)
                .HasColumnName("usuario_senha")
                .HasMaxLength(100)
                .IsRequired();


            builder.Property(x => x.SaldoInicial)
                .HasColumnName("usuario_saldo_cadastro")
                .HasPrecision(18, 2)
                .IsRequired();


            builder.Property(x => x.FotoPerfil)
                .HasColumnName("usuario_foto_perfil")
                .HasMaxLength(100);

            builder.Property(x => x.DataCadastro)
                .HasColumnName("usuario_data_cadastro")
                .IsRequired();

            builder.Property(x => x.Ativo)
                .HasColumnName("usuario_ativo")
                .IsRequired();
        }
    }

}
