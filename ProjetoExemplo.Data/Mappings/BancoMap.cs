using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Data.Mappings
{
    public class BancoMap : IEntityTypeConfiguration<BancoEntity>
    {
        public void Configure(EntityTypeBuilder<BancoEntity> builder)
        {
            builder.ToTable("Banco".ToLower());
            
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("Id".ToLower());

            builder.Property(x => x.NomeBanco)
                .HasColumnName("NomeBanco".ToLower())
                .HasColumnType("varchar")
                .HasMaxLength(200);

            builder.Property(x => x.CodigoBanco)
                .HasColumnName("CodigoBanco".ToLower());

            builder.Property(x => x.PercentualJuros)
                .HasColumnName("PercentualJuros".ToLower())
                .HasColumnType("numeric");
        }
    }
}