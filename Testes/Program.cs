// Testes sem banco: usam a guarda em memória e nunca criam o DBAccess.
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using App.Controllers;
using App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;

const string Png = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==";

var falhas = 0;

void Conferir(string nome, bool passou)
{
    Console.WriteLine($"{(passou ? "ok    " : "FALHOU")} {nome}");
    if (!passou) falhas++;
}

(GuardaEmMemoria guarda, ChegadaController controller, IActionResult resposta) Salvar(ChegadaForm form)
{
    var guarda = new GuardaEmMemoria();
    var controller = new ChegadaController(guarda, NullLogger<ChegadaController>.Instance);
    return (guarda, controller, controller.Index(form));
}

ChegadaForm Formulario(string? assinatura, string? marcas = null) => new()
{
    Placa = "ABC1D23",
    Cliente = "Ana Exemplo",
    ClienteId = "000000000000000000000001",
    Assinatura = assinatura,
    Marcas = marcas
};

// Placas
Conferir("placa antiga com traço", Validacao.Placa("abc-1234") == "ABC1234");
Conferir("placa antiga sem traço", Validacao.Placa("ABC1234") == "ABC1234");
Conferir("placa Mercosul", Validacao.Placa(" abc1d23 ") == "ABC1D23");

foreach (var errada in new[] { "", "AB12345", "ABCD123", "ABC123", "ABC12345", "ABC-1D23", "1BC1D23" })
    Conferir($"placa errada recusada: \"{errada}\"", Validacao.Placa(errada) == null);

// Salvar sem assinatura
foreach (var (caso, assinatura) in new[] { ("vazia", ""), ("que não é PNG", "data:image/png;base64,AAAA") })
{
    var (guarda, controller, resposta) = Salvar(Formulario(assinatura));
    Conferir($"não salva com assinatura {caso}",
        resposta is ViewResult
        && guarda.Ultimas(1).Count == 0
        && controller.ModelState.Values.SelectMany(v => v.Errors).Any(e => e.ErrorMessage.Contains("assinatura")));
}

// Nome do lugar de cada marca
{
    var marcas = "[{\"tipo\":\"risco\",\"lugar\":\"Capô\",\"x\":280,\"y\":240},"
           + "{\"tipo\":\"amassado\",\"lugar\":\"Porta dianteira esquerda\",\"x\":195,\"y\":350},"
           + "{\"tipo\":\"quebrado\",\"lugar\":\"Lanterna direita\",\"x\":343,\"y\":678}]";
    var (guarda, _, resposta) = Salvar(Formulario(Png, marcas));
    var salva = guarda.Ultimas(1).SingleOrDefault();
    Conferir("salva com assinatura", resposta is RedirectToActionResult && salva != null && ObjectId.TryParse(salva.Id, out _));
    Conferir("cada marca guarda o seu lugar", salva != null && salva.Marcas.Select(m => m.Lugar)
        .SequenceEqual(new[] { "Capô", "Porta dianteira esquerda", "Lanterna direita" }));
}

// Cliente: vale o Id que a busca entregou
{
    var semCliente = Formulario(Png);
    semCliente.ClienteId = "000000000000000000000009";
    var (guarda, controller, resposta) = Salvar(semCliente);
    Conferir("não salva com cliente que não está no cadastro",
        resposta is ViewResult && guarda.Ultimas(1).Count == 0
        && controller.ModelState.Values.SelectMany(v => v.Errors).Any(e => e.ErrorMessage.Contains("cliente")));

    var busca = new GuardaEmMemoria().BuscarClientes("exemplo");
    Conferir("a busca traz só os clientes com o texto digitado", busca.Select(c => c.Nome).SequenceEqual(new[] { "Ana Exemplo", "Bruno Exemplo" }));
    Conferir("a busca tem teto", ListaClientes.MaximoNaBusca == 20);
}

Conferir("marca sem lugar é recusada", Validacao.Marcas("[{\"tipo\":\"risco\",\"lugar\":\"\",\"x\":1,\"y\":1}]") == null);

// Os nomes que o desenho dá a cada peça (o toque na tela lê o data-lugar)
string Aqui([CallerFilePath] string arquivo = "") => Path.GetDirectoryName(arquivo)!;
var desenho = File.ReadAllText(Path.Combine(Aqui(), "..", "App", "Views", "Chegada", "_Carro.cshtml"));

var lugares = Regex.Matches(desenho, "data-lugar=\"([^\"]+)\"")
    .SelectMany(m => new[] { ("esquerdo", "esquerda"), ("direito", "direita") }
        .Select(lado => m.Groups[1].Value.Replace("@lado.O", lado.Item1).Replace("@lado.A", lado.Item2)))
    .ToHashSet();

foreach (var lugar in new[]
{
    "Capô", "Teto", "Para-brisa", "Vidro traseiro", "Tampa do porta-malas",
    "Porta dianteira esquerda", "Porta dianteira direita", "Porta traseira esquerda", "Porta traseira direita",
    "Paralama dianteiro esquerdo", "Paralama traseiro direito",
    "Para-choque dianteiro", "Para-choque traseiro",
    "Farol esquerdo", "Lanterna direita", "Roda dianteira esquerda", "Retrovisor direito"
})
    Conferir($"o desenho tem o lugar \"{lugar}\"", lugares.Contains(lugar));

// Toda peça desenhada tem nome, ela mesma ou o grupo dela (as rodas)
var semNome = Regex.Matches(Regex.Replace(desenho, "(?s)<g data-lugar=.*?</g>", ""), "<(path|circle|rect|polygon)\\b[^>]*>")
    .Count(m => !m.Value.Contains("data-lugar="));
Conferir("nenhuma peça do carro está sem nome", semNome == 0);

Console.WriteLine(falhas == 0 ? "\nTodos os testes passaram." : $"\n{falhas} teste(s) falharam.");
return falhas == 0 ? 0 : 1;
