using System; 
using System.Collections.Generic; 
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema; 

namespace CoreFiscal.Api.Models 
{ 
    public class NFe 
    { 
        [Key] 
        public int Id { get; set; } 

        [Required] 
        [StringLength(9)] 
        public string Numero { get; set; } 

        [Required] 
        [StringLength(3)] 
        public string Serie { get; set; } 

        [Required] 
        [StringLength(44)] 
        public string ChaveAcesso { get; set; } 

        [Required] 
        public DateTime DataEmissao { get; set; } 

        [Required] 
        [Column(TypeName = "decimal(15, 2)")] 
        public decimal ValorTotal { get; set; } 

        [Required] 
        [StringLength(20)] 
        public string Status { get; set; } = "PENDENTE"; // PENDENTE, AUTORIZADA, CANCELADA, REJEITADA 

        // Dados do emitente 
        [Required] 
        [StringLength(14)] 
        public string EmitenteCnpj { get; set; } 

        [Required] 
        [StringLength(200)] 
        public string EmitenteRazaoSocial { get; set; } 

        [StringLength(200)] 
        public string EmitenteNomeFantasia { get; set; } 

        public string EmitenteEndereco { get; set; } 

        // Dados do destinatário 
        [Required] 
        [StringLength(14)] 
        public string DestinatarioCpfCnpj { get; set; } 

        [Required] 
        [StringLength(200)] 
        public string DestinatarioNome { get; set; } 

        public string DestinatarioEndereco { get; set; } 

        // Dados fiscais 
        [Required] 
        [StringLength(200)] 
        public string NaturezaOperacao { get; set; } 

        [Required] 
        [StringLength(4)] 
        public string Cfop { get; set; } 

        // Metadados 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; 

        // Relacionamento 
        public ICollection<ItemNFe> Itens { get; set; } 
    } 

    public class ItemNFe 
    { 
        [Key] 
        public int Id { get; set; } 

        [Required] 
        public int NFeId { get; set; } 

        [ForeignKey("NFeId")] 
        public NFe NFe { get; set; } 

        [Required] 
        public int NumeroItem { get; set; } 

        [Required] 
        [StringLength(60)] 
        public string CodigoProduto { get; set; } 

        [Required] 
        [StringLength(120)] 
        public string Descricao { get; set; } 

        [Required] 
        [StringLength(8)] 
        public string Ncm { get; set; } 

        [Required] 
        [StringLength(4)] 
        public string Cfop { get; set; } 

        [Required] 
        [StringLength(6)] 
        public string Unidade { get; set; } 

        [Required] 
        [Column(TypeName = "decimal(15, 4)")] 
        public decimal Quantidade { get; set; } 

        [Required] 
        [Column(TypeName = "decimal(15, 4)")] 
        public decimal ValorUnitario { get; set; } 

        [Required] 
        [Column(TypeName = "decimal(15, 2)")] 
        public decimal ValorTotal { get; set; } 

        // Impostos 
        [StringLength(3)] 
        public string IcmsCst { get; set; } 

        [Column(TypeName = "decimal(5, 2)")] 
        public decimal? IcmsAliquota { get; set; } 

        [Column(TypeName = "decimal(15, 2)")] 
        public decimal? IcmsValor { get; set; } 

        [StringLength(2)] 
        public string PisCst { get; set; } 

        [Column(TypeName = "decimal(5, 2)")] 
        public decimal? PisAliquota { get; set; } 

        [Column(TypeName = "decimal(15, 2)")] 
        public decimal? PisValor { get; set; } 

        [StringLength(2)] 
        public string CofinsCst { get; set; } 

        [Column(TypeName = "decimal(5, 2)")] 
        public decimal? CofinsAliquota { get; set; } 

        [Column(TypeName = "decimal(15, 2)")] 
        public decimal? CofinsValor { get; set; } 
    } 

    public class NFCe 
    { 
        [Key] 
        public int Id { get; set; } 

        [Required] 
        [StringLength(9)] 
        public string Numero { get; set; } 

        [Required] 
        [StringLength(3)] 
        public string Serie { get; set; } 

        [Required] 
        [StringLength(44)] 
        public string ChaveAcesso { get; set; } 

        [Required] 
        public DateTime DataEmissao { get; set; } 

        [Required] 
        [Column(TypeName = "decimal(15, 2)")] 
        public decimal ValorTotal { get; set; } 

        [Required] 
        [StringLength(20)] 
        public string Status { get; set; } = "PENDENTE"; 

        // Dados do emitente 
        [Required] 
        [StringLength(14)] 
        public string EmitenteCnpj { get; set; } 

        [Required] 
        [StringLength(200)] 
        public string EmitenteRazaoSocial { get; set; } 

        [StringLength(200)] 
        public string EmitenteNomeFantasia { get; set; } 

        // Dados do consumidor (opcional para NFCe) 
        [StringLength(14)] 
        public string ConsumidorCpfCnpj { get; set; } 

        [StringLength(200)] 
        public string ConsumidorNome { get; set; } 

        // Metadados 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; 
    } 
}

