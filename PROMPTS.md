# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 19:29:24

Leia a pasta carro-na-chegada. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para oficina: uma tela só, em que o mecânico marca no desenho do carro os riscos e amassados que já vieram, e o cliente assina na tela. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 19:30:45

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 19:31:35

Agora a página. Deixe só uma, abrindo direto no início, com o título Carro na Chegada. Troque a barra cinza do modelo por um topo próprio, com a placa do carro bem grande, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 19:33:32

Desenhe a tela. O carro em SVG, visto de cima, com as laterais, a frente e a traseira abertas em volta, como planta de funilaria. Um toque no desenho põe uma marca numerada: risco, amassado ou quebrado, cada um com uma forma diferente. Do lado, a lista das marcas, com o número e o lugar. Embaixo, um quadro branco para a assinatura. Cores: fundo branco, linhas do carro em azul-marinho, marcas em vermelho. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes.

## Pedido 5, 19/12/2026 às 19:35:52

Agora o funcionamento. Antes de tocar no carro, a pessoa escolhe o tipo: risco, amassado ou quebrado. O lugar, como porta dianteira esquerda ou capô, sai sozinho da parte tocada. Dá para apagar uma marca. A assinatura é feita com o dedo ou com o mouse, com pouco JavaScript. No servidor, em C#, só salva com a placa certa, no padrão antigo ou Mercosul, e com a assinatura.

## Pedido 6, 19/12/2026 às 19:38:04

Grave no banco do ERP, em uma coleção própria, usando o DBAccess. Guarde a chegada com data e hora, placa, cliente, marcas e assinatura. O cliente vem do cadastro do ERP, só para leitura. Depois de salva, a chegada não muda mais. Mostre as últimas chegadas embaixo, cada uma com o desenho pequeno do carro e as marcas, e o clique abre para imprimir em uma folha. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 19:40:50

Por último, crie um projeto Testes, pequeno e sem banco de dados: placa antiga, placa Mercosul, placa errada, salvar sem assinatura e o nome do lugar de cada marca. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
