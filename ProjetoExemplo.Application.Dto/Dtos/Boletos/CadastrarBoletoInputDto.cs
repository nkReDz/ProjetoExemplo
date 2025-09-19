namespace ProjetoExemplo.Application.Dto
{
    /// <summary>
    /// Boleto
    /// </summary>
    public class CadastrarBoletoInputDto
    {
        /// <summary>
        /// Id do boleto. Ex: 1.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Id do banco. Ex: 5.
        /// </summary>
        public int BancoId { get; set; }

        /// <summary>
        /// Nome do pagador. Ex: "José da Silva".
        /// </summary>
        public string? NomePagador { get; set; }

        /// <summary>
        /// CPF ou CNPJ do pagador. Obs: Permite letras.
        /// Ex, CPF: "000.000.000-00" ou "00000000000".
        /// Ex, CNPJ: "00.000.000/0001-01" ou "00000000000101".
        /// </summary>
        public string? CpfCnpjPagador { get; set; }

        /// <summary>
        /// Nome do beneficiário. Ex: "Maria da Silva".
        /// </summary>
        public string? NomeBeneficiario { get; set; }

        /// <summary>
        /// CPF ou CNPJ do beneficiário. Obs: Permite letras.
        /// Ex, CPF: "000.000.000-00" ou "00000000000".
        /// Ex, CNPJ: "00.000.000/0001-01" ou "00000000000101".
        /// </summary>
        public string? CpfCnpjBeneficiario { get; set; }

        /// <summary>
        /// Valor do boleto. Ex: 1523.55
        /// Obs: Se estiver vencido retornará o valor total (valor do boleto + juros).
        /// </summary>
        public decimal Valor { get; set; }

        /// <summary>
        /// Data do vencimento. Ex: yyyy-MM-dd.
        /// </summary>
        public DateTime DataVencimento { get; set; }

        /// <summary>
        /// Observações. Ex: "Boleto de pagamento de salário".
        /// </summary>
        public string? Observacao { get; set; }
    }
}