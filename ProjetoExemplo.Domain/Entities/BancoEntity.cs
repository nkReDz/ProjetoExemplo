using ProjetoExemplo.Domain.Core.Entities;

namespace ProjetoExemplo.Domain.Entities
{
    public class BancoEntity : Entity
    {
        public int Id { get; set; }
        public string NomeBanco { get; set; }
        public int CodigoBanco { get; set; }
        public decimal PercentualJuros { get; set; }

        public virtual List<BoletoEntity> Boletos { get; set; }
    }
}