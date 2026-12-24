using App.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace App.Controllers
{
    public class ChegadaController : Controller
    {
        private const int QuantasMostrar = 12;
        private const int MinimoNaBusca = 2;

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
            return Tela(new ChegadaForm());
        }

        /// <summary>Clientes do cadastro com o texto digitado no nome. A tela chama enquanto a pessoa digita.</summary>
        [HttpGet]
        public IActionResult Clientes(string? termo)
        {
            termo = (termo ?? "").Trim();
            if (termo.Length < MinimoNaBusca || termo.Length > ChegadaForm.MaximoDoCliente)
                return Json(Array.Empty<object>());

            try
            {
                return Json(_guarda.BuscarClientes(termo).Select(c => new { id = c.Id, rotulo = c.Rotulo }));
            }
            catch (Exception erro) when (erro is MongoException or TimeoutException)
            {
                _log.LogError(erro, "Falha ao buscar clientes");
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        }

        // A proteção antiforgery é ligada no Program.cs, fora do modo de exemplo.
        [HttpPost]
        public IActionResult Index(ChegadaForm form)
        {
            // Vale o Id que a busca da tela entregou: só esse cliente é lido no cadastro.
            var cliente = LerCliente(form.ClienteId);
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

            return Tela(form);
        }

        [HttpGet]
        public IActionResult Imprimir(string? id)
        {
            var chegada = ObjectId.TryParse(id, out _) ? _guarda.Buscar(id!) : null;
            return chegada == null ? NotFound() : View(chegada);
        }

        private ClienteErp? LerCliente(string? id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            try
            {
                return _guarda.Cliente(id!);
            }
            catch (Exception erro) when (erro is MongoException or TimeoutException)
            {
                _log.LogError(erro, "Falha ao ler o cliente");
                ModelState.AddModelError("", "Não deu para ler o cadastro de clientes no banco.");
                return null;
            }
        }

        private IActionResult Tela(ChegadaForm form)
        {
            var ultimas = Ler(() => _guarda.Ultimas(QuantasMostrar), "as últimas chegadas");
            ViewData["ModoExemplo"] = _guarda.ModoExemplo;
            ViewData["Tela"] = new TelaChegada(ultimas);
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
