# Carro na chegada

App simples para oficina, sobre o modelo de telas do Venda ERP. É **uma tela só**: o mecânico marca no desenho do carro os riscos e amassados que já vieram, e o cliente assina na própria tela.

## Tecnologia

- Razor com HTML, CSS e SVG puros.
- O mínimo de JavaScript.
- Nada de Angular, de outro framework ou de biblioteca nova.

## O que não tocar

- Trabalhe só nesta pasta (`carro-na-chegada`).
- Não altere nada em `App/VendaERP.Core` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Em `App/Program.cs`, não altere as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`.
- Não abra o `appsettings.Local.json`.

## Como trabalhar

- O app já roda com `dotnet watch` na porta 5210. Não inicie outro.
- Não abra navegador: a página já fica aberta ao lado, na prévia do VS Code.
- Mude os arquivos pela edição normal, sem script no terminal.
- Não instale pacotes nem baixe programas.

## Modo de exemplo

Vale em ambiente de desenvolvimento com a variável `DADOS_DE_EXEMPLO=1`.

- Os dados ficam só na memória. Nada é lido nem gravado no banco.
- A página precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.
- Essa exceção de cookie vale **só neste modo**. Fora dele, a proteção normal do formulário (antiforgery) continua ligada.

## Gravação no banco

Para um registro novo, a classe fica fora do Core (em `App/Models`) e o repositório vem de `_db.GetRepositoryFromType<T>()`.

- As chegadas vão para a coleção própria `ChegadaCarro`, com `Collection.InsertOne`. O `Add` e o `AddRange` do `MongoRepository` estão com o `InsertOne` comentado e não gravam nada.
- Uma chegada salva não muda: não crie alteração nem exclusão.
- O cadastro de clientes (`_repositoryPessoa`) é **somente leitura**.
- Data e hora são gravadas em UTC e mostradas no horário de Brasília.
