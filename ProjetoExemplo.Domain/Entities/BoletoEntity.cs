using ProjetoExemplo.Domain.Core.Entities;

namespace ProjetoExemplo.Domain.Entities
{
    public class BoletoEntity : Entity
    {
        public int Id { get; set; }
        public int BancoId { get; set; }
        public string NomePagador { get; set; }
        public string CpfCnpjPagador { get; set; }
        public string NomeBeneficiario { get; set; }
        public string CpfCnpjBeneficiario { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public string? Observacao { get; set; }

        public virtual BancoEntity Banco { get; set; }
    }
}