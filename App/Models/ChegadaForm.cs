namespace App.Models
{
    /// <summary>O que a tela envia ao salvar.</summary>
    public class ChegadaForm
    {
        public string? Placa { get; set; }
        public string? Cliente { get; set; }
        public string? Tipo { get; set; }
        /// <summary>Lista de marcas em JSON.</summary>
        public string? Marcas { get; set; }
        public string? Assinatura { get; set; }
    }
}
