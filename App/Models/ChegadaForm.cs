using System.ComponentModel.DataAnnotations;

namespace App.Models
{
    /// <summary>O que a tela envia ao salvar. Os tamanhos são conferidos aqui, antes de qualquer outra regra.</summary>
    public class ChegadaForm
    {
        public const int MaximoDoCliente = 150;

        [StringLength(10, ErrorMessage = "A placa tem letras demais.")]
        public string? Placa { get; set; }

        [StringLength(MaximoDoCliente, ErrorMessage = "O nome do cliente tem letras demais.")]
        public string? Cliente { get; set; }

        /// <summary>Id do cliente escolhido na busca da tela.</summary>
        [StringLength(24, ErrorMessage = "Escolha um cliente da lista do cadastro.")]
        public string? ClienteId { get; set; }

        [StringLength(40, ErrorMessage = "Escolha o tipo de marca de novo.")]
        public string? Tipo { get; set; }

        /// <summary>Lista de marcas em JSON.</summary>
        [StringLength(20000, ErrorMessage = "Há marcas demais. Marque o carro de novo.")]
        public string? Marcas { get; set; }

        [StringLength(Validacao.MaximoDaAssinatura, ErrorMessage = "A assinatura ficou grande demais. Limpe e assine de novo.")]
        public string? Assinatura { get; set; }
    }
}