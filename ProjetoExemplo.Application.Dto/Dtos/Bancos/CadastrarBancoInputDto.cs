namespace ProjetoExemplo.Application.Dto
{
    /// <summary>
    /// Banco.
    /// </summary>
    public class CadastrarBancoInputDto
    {
        /// <summary>
        /// Id do banco. Ex: 1.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do banco. Ex: "Banco do Brasil".
        /// </summary>
        public string? NomeBanco { get; set; }

        /// <summary>
        /// Codigo do banco. Ex: 100.
        /// </summary>
        public int CodigoBanco { get; set; }

        /// <summary>
        /// Percentual de juros. Ex: 15.2345
        /// </summary>
        public decimal PercentualJuros { get; set; }
    }
}