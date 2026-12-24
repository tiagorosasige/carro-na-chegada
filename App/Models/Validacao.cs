using System.Text.Json;
using System.Text.RegularExpressions;

namespace App.Models
{
    public static class Validacao
    {
        // Padrão antigo (ABC-1234 ou ABC1234) ou Mercosul (ABC1D23)
        private static readonly Regex FormatoPlaca =
            new(@"\A(?:[A-Z]{3}-?[0-9]{4}|[A-Z]{3}[0-9][A-Z][0-9]{2})\z");

        private static readonly string[] Tipos = { "risco", "amassado", "quebrado" };

        private const string PrefixoPng = "data:image/png;base64,";

        /// <summary>Limite para a chegada caber em uma folha impressa.</summary>
        public const int MaximoMarcas = 60;

        /// <summary>Tamanho máximo da assinatura em texto (PNG em data URL).</summary>
        public const int MaximoDaAssinatura = 500_000;

        /// <summary>Devolve a placa em maiúsculas e sem traço, ou null se não for válida.</summary>
        public static string? Placa(string? texto)
        {
            var placa = (texto ?? "").Trim().ToUpperInvariant();
            return FormatoPlaca.IsMatch(placa) ? placa.Replace("-", "") : null;
        }

        public static bool Assinatura(string? dados)
        {
            if (dados == null || dados.Length > MaximoDaAssinatura || !dados.StartsWith(PrefixoPng, StringComparison.Ordinal))
                return false;

            var base64 = dados.Substring(PrefixoPng.Length);
            var bytes = new byte[base64.Length];
            return Convert.TryFromBase64String(base64, bytes, out var tamanho)
                && tamanho > 8
                && bytes[0] == 0x89 && bytes[1] == 'P' && bytes[2] == 'N' && bytes[3] == 'G';
        }

        /// <summary>Lê as marcas. Lista vazia vale: o carro pode chegar sem avaria. Null se o conteúdo for inválido.</summary>
        public static List<MarcaCarro>? Marcas(string? json)
        {
            if (string.IsNullOrEmpty(json))
                return new List<MarcaCarro>();

            try
            {
                var marcas = JsonSerializer.Deserialize<List<MarcaCarro>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var validas = marcas != null && marcas.Count <= MaximoMarcas && marcas.All(m =>
                    m != null && Tipos.Contains(m.Tipo) && !string.IsNullOrWhiteSpace(m.Lugar) && m.Lugar.Length <= 80
                    && m.X is >= 0 and <= 560 && m.Y is >= 0 and <= 770);

                return validas ? marcas : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
