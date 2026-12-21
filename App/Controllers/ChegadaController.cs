using App.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace App.Controllers
{
    public class ChegadaController : Controller
    {
        private const int QuantasMostrar = 12;

        private readonly IGuardaChegada _guarda;
        private readonly ILogger<ChegadaController> _log;

        public ChegadaController(IGuardaChegada guarda, ILogger<ChegadaController> log)
        {
            _guarda = guarda;
            _log = log;
        }

        [HttpGet]
        public IActionResult Index(string? salvo)
        {
            ViewData["Salvo"] = Validacao.Placa(salvo);
            return Tela(new ChegadaForm(), LerClientes());
        }

        // A proteção antiforgery é ligada no Program.cs, fora do modo de exemplo.
        [HttpPost]
        public IActionResult Index(ChegadaForm form)
        {
            var clientes = LerClientes();
            var cliente = clientes.FirstOrDefault(c =>
                string.Equals(c.Rotulo, form.Cliente?.Trim(), StringComparison.OrdinalIgnoreCase));
            var placa = Validacao.Placa(form.Placa);
            var marcas = Validacao.Marcas(form.Marcas);

            if (placa == null)
                ModelState.AddModelError("", "Confira a placa. Use ABC-1234 (antiga) ou ABC1D23 (Mercosul).");

            if (cliente == null)
                ModelState.AddModelError("", "Escolha um cliente da lista do cadastro.");

            if (!Validacao.Assinatura(form.Assinatura))
                ModelState.AddModelError("", "Falta a assinatura do cliente.");

            if (marcas == null)
            {
                ModelState.AddModelError("", $"Não deu para ler as marcas (o máximo é {Validacao.MaximoMarcas}). Marque o carro de novo.");
                form.Marcas = null;
            }

            if (ModelState.IsValid)
            {
                var chegada = new ChegadaCarro
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Data = DateTime.UtcNow,
                    Placa = placa!,
                    ClienteID = cliente!.Id,
                    Cliente = cliente.Nome,
                    Marcas = marcas!,
                    Assinatura = form.Assinatura!
                };

                try
                {
                    _guarda.Salvar(chegada);
                    return RedirectToAction(nameof(Index), new { salvo = placa });
                }
                catch (Exception erro) when (erro is MongoException or TimeoutException)
                {
                    _log.LogError(erro, "Falha ao salvar a chegada");
                    ModelState.AddModelError("", "O banco não confirmou a gravação. Veja nas últimas chegadas antes de salvar de novo.");
                }
            }

            return Tela(form, clientes);
        }

        [HttpGet]
        public IActionResult Imprimir(string? id)
        {
            var chegada = ObjectId.TryParse(id, out _) ? _guarda.Buscar(id!) : null;
            return chegada == null ? NotFound() : View(chegada);
        }

        private IReadOnlyList<ClienteErp> LerClientes() => Ler(_guarda.Clientes, "o cadastro de clientes");

        private IActionResult Tela(ChegadaForm form, IReadOnlyList<ClienteErp> clientes)
        {
            var ultimas = Ler(() => _guarda.Ultimas(QuantasMostrar), "as últimas chegadas");
            ViewData["ModoExemplo"] = _guarda.ModoExemplo;
            ViewData["Tela"] = new TelaChegada(clientes, ultimas);
            return View(nameof(Index), form);
        }

        // Se o banco não responder, a tela abre assim mesmo e avisa.
        private IReadOnlyList<T> Ler<T>(Func<IReadOnlyList<T>> leitura, string oQue)
        {
            try
            {
                return leitura();
            }
            catch (Exception erro) when (erro is MongoException or TimeoutException)
            {
                _log.LogError(erro, "Falha ao ler {OQue}", oQue);
                ModelState.AddModelError("", $"Não deu para ler {oQue} no banco.");
                return Array.Empty<T>();
            }
        }
    }
}
