using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Data.Mappings
{
    public class BoletoMap : IEntityTypeConfiguration<BoletoEntity>
    {
        public void Configure(EntityTypeBuilder<BoletoEntity> builder)
        {
            builder.ToTable("Boleto".ToLower());

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("Id".ToLower());

            builder.Property(x => x.NomePagador)
                .HasColumnName("NomePagador".ToLower())
                .HasColumnType("varchar")
                .HasMaxLength(200);

            builder.Property(x => x.CpfCnpjPagador)
                .HasColumnName("CpfCnpjPagador".ToLower())
                .HasColumnType("varchar")
                .HasMaxLength(25);

            builder.Property(x => x.NomeBeneficiario)
                .HasColumnName("NomeBeneficiario".ToLower())
                .HasColumnType("varchar")
                .HasMaxLength(200);

            builder.Property(x => x.CpfCnpjBeneficiario)
                .HasColumnName("CpfCnpjBeneficiario".ToLower())
                .HasColumnType("varchar")
                .HasMaxLength(25);

            builder.Property(x => x.Valor)
                .HasColumnName("Valor".ToLower())
                .HasColumnType("numeric");

            builder.Property(x => x.DataVencimento)
                .HasColumnName("DataVencimento".ToLower())
                .HasColumnType("date");

            builder.Property(x => x.Observacao)
                .HasColumnName("Observacao".ToLower())
                .HasColumnType("varchar")
                .HasMaxLength(255);

            builder.Property(x => x.BancoId)
                .HasColumnName("BancoId".ToLower());

            builder.HasOne(x => x.Banco)
                .WithMany(y => y.Boletos)
                .HasForeignKey(x => x.BancoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}