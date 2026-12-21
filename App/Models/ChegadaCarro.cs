using MongoDB.Bson.Serialization.Attributes;
using VendaERP.Core;

namespace App.Models
{
    /// <summary>
    /// Registro do carro como chegou na oficina. Coleção própria: ChegadaCarro.
    /// Depois de salvo não muda: o app só insere e lê.
    /// </summary>
    public class ChegadaCarro : Entity
    {
        /// <summary>Data e hora em UTC. A tela mostra no horário de Brasília.</summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Data { get; set; }
        public string Placa { get; set; } = "";
        public string ClienteID { get; set; } = "";
        /// <summary>Nome do cliente no momento da chegada.</summary>
        public string Cliente { get; set; } = "";
        public List<MarcaCarro> Marcas { get; set; } = new();
        /// <summary>Imagem PNG da assinatura, em data URL.</summary>
        public string Assinatura { get; set; } = "";
    }

    public class MarcaCarro
    {
        public string Tipo { get; set; } = "";
        public string Lugar { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
    }

    /// <summary>Cliente do cadastro do ERP. O rótulo é o que se escolhe na tela.</summary>
    public record ClienteErp(string Id, string Nome, string Rotulo);

    /// <summary>O que o desenho do carro precisa. Id só no desenho em que se toca.</summary>
    public record CarroDesenho(string? Id, IReadOnlyList<MarcaCarro> Marcas);

    /// <summary>Dados da tela além do formulário.</summary>
    public record TelaChegada(IReadOnlyList<ClienteErp> Clientes, IReadOnlyList<ChegadaCarro> Ultimas);

    public static class Brasilia
    {
        private static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public static string DataHora(DateTime data) =>
            TimeZoneInfo.ConvertTimeFromUtc(data.ToUniversalTime(), Fuso)
                .ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
    }
}
