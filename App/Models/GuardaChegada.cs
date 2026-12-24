using System.Collections.Concurrent;
using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Models
{
    /// <summary>Não há como alterar nem apagar uma chegada: só inserir e ler.</summary>
    public interface IGuardaChegada
    {
        bool ModoExemplo { get; }
        /// <summary>Clientes do cadastro que têm o texto digitado no nome, até MaximoNaBusca.</summary>
        IReadOnlyList<ClienteErp> BuscarClientes(string? termo);
        /// <summary>O cliente escolhido na tela, pelo Id. Null se não existir no cadastro.</summary>
        ClienteErp? Cliente(string id);
        void Salvar(ChegadaCarro chegada);
        IReadOnlyList<ChegadaCarro> Ultimas(int quantas);
        ChegadaCarro? Buscar(string id);
    }

    /// <summary>Banco do ERP, pelo DBAccess.</summary>
    public class GuardaNoBanco : IGuardaChegada
    {
        private readonly DBAccess _db;

        public GuardaNoBanco(DBAccess db)
        {
            _db = db;
        }

        public bool ModoExemplo => false;

        private IMongoCollection<ChegadaCarro> Chegadas =>
            _db.GetRepositoryFromType<ChegadaCarro>().Collection;

        // Cadastro de pessoas: somente leitura, e só os campos do nome.
        // A busca, a ordem e o limite ficam no banco: o cadastro nunca vem inteiro.
        public IReadOnlyList<ClienteErp> BuscarClientes(string? termo)
        {
            var f = Builders<DtoPessoa>.Filter;
            var pessoas = _db._repositoryPessoa.Collection
                .Find(f.Eq(p => p.Cliente, true) & BuscaTexto.Filtro<DtoPessoa>(termo, p => p.NomeFantasia, p => p.RazaoSocial))
                .SortBy(p => p.NomeFantasia)
                .Limit(ListaClientes.MaximoNaBusca)
                .Project(p => new { p.Id, p.NomeFantasia, p.RazaoSocial, p.Codigo })
                .ToList();

            return ListaClientes.Montar(pessoas.Select(p => (p.Id, ListaClientes.Nome(p.NomeFantasia, p.RazaoSocial), (string?)p.Codigo)));
        }

        public ClienteErp? Cliente(string id)
        {
            var pessoa = _db._repositoryPessoa.Collection
                .Find(p => p.Id == id && p.Cliente)
                .Project(p => new { p.Id, p.NomeFantasia, p.RazaoSocial })
                .FirstOrDefault();

            var nome = pessoa == null ? null : ListaClientes.Nome(pessoa.NomeFantasia, pessoa.RazaoSocial);
            return string.IsNullOrWhiteSpace(nome) ? null : new ClienteErp(pessoa!.Id, nome.Trim(), nome.Trim());
        }

        // Direto na coleção: o Add do repositório do Core não grava.
        public void Salvar(ChegadaCarro chegada) => Chegadas.InsertOne(chegada);

        public IReadOnlyList<ChegadaCarro> Ultimas(int quantas) =>
            Chegadas.Find(_ => true).SortByDescending(c => c.Data).Limit(quantas).ToList();

        public ChegadaCarro? Buscar(string id) =>
            Chegadas.Find(c => c.Id == id).FirstOrDefault();
    }

    /// <summary>Modo de exemplo: os registros somem quando o app reinicia. Não usa o DBAccess.</summary>
    public class GuardaEmMemoria : IGuardaChegada
    {
        private readonly ConcurrentQueue<ChegadaCarro> _chegadas = new();

        public bool ModoExemplo => true;

        private static readonly IReadOnlyList<ClienteErp> Exemplos = ListaClientes.Montar(new (string, string?, string?)[]
        {
            ("000000000000000000000001", "Ana Exemplo", "1"),
            ("000000000000000000000002", "Bruno Exemplo", "2"),
            ("000000000000000000000003", "Oficina Modelo Ltda", "3")
        });

        public IReadOnlyList<ClienteErp> BuscarClientes(string? termo) => Exemplos
            .Where(c => c.Nome.Contains((termo ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            .Take(ListaClientes.MaximoNaBusca)
            .ToList();

        public ClienteErp? Cliente(string id) => Exemplos.FirstOrDefault(c => c.Id == id);

        public void Salvar(ChegadaCarro chegada) => _chegadas.Enqueue(chegada);

        public IReadOnlyList<ChegadaCarro> Ultimas(int quantas) =>
            _chegadas.Reverse().Take(quantas).ToList();

        public ChegadaCarro? Buscar(string id) => _chegadas.FirstOrDefault(c => c.Id == id);
    }

    public static class ListaClientes
    {
        /// <summary>Quantos clientes a busca da tela traz por vez.</summary>
        public const int MaximoNaBusca = 20;

        /// <summary>Nome fantasia ou, na falta dele, a razão social.</summary>
        public static string? Nome(string? nomeFantasia, string? razaoSocial) =>
            string.IsNullOrWhiteSpace(nomeFantasia) ? razaoSocial : nomeFantasia;

        /// <summary>Nomes repetidos ganham o código, para dar para escolher o certo.</summary>
        public static IReadOnlyList<ClienteErp> Montar(IEnumerable<(string Id, string? Nome, string? Codigo)> pessoas)
        {
            return pessoas
                .Where(p => !string.IsNullOrWhiteSpace(p.Nome))
                .GroupBy(p => p.Nome!.Trim(), StringComparer.OrdinalIgnoreCase)
                .SelectMany(grupo => grupo.Select(p => new ClienteErp(p.Id, grupo.Key,
                    grupo.Count() == 1
                        ? grupo.Key
                        : $"{grupo.Key} (código {(string.IsNullOrWhiteSpace(p.Codigo) ? p.Id : p.Codigo)})")))
                .OrderBy(c => c.Rotulo, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
