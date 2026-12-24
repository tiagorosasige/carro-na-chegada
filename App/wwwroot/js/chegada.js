// Só o que HTML e CSS não fazem: pôr marcas no desenho e desenhar a assinatura.
(function () {
    const SVG = "http://www.w3.org/2000/svg";
    const carro = document.getElementById("carro");
    const camada = carro.querySelector(".camada");
    const lista = document.getElementById("lista");
    const semMarcas = document.getElementById("sem-marcas");
    const modelo = document.getElementById("item-marca");
    const quadro = document.getElementById("assinatura");
    const aviso = document.getElementById("aviso-assinatura");
    const caneta = quadro.getContext("2d");
    const avisoTipo = document.getElementById("aviso-tipo");
    const campoMarcas = document.getElementById("campo-marcas");
    const campoAssinatura = document.getElementById("campo-assinatura");

    const marcas = [];
    let assinado = false;
    let traco = null; // dedo ou mouse que está assinando

    function criar(nome, atributos) {
        const elemento = document.createElementNS(SVG, nome);
        for (const chave in atributos) elemento.setAttribute(chave, atributos[chave]);
        return elemento;
    }

    function preencherNumero(texto, numero, tipo) {
        texto.textContent = numero;
        texto.setAttribute("y", tipo === "quebrado" ? 9 : 5); // o triângulo tem o centro mais baixo
    }

    function redesenhar() {
        camada.replaceChildren();
        lista.replaceChildren();
        semMarcas.hidden = marcas.length > 0;

        marcas.forEach(function (marca, indice) {
            const numero = indice + 1;

            const grupo = criar("g", { transform: "translate(" + marca.x + " " + marca.y + ")" });
            const texto = criar("text", { class: "numero", "text-anchor": "middle" });
            preencherNumero(texto, numero, marca.tipo);
            grupo.append(criar("use", { href: "#forma-" + marca.tipo }), texto);
            camada.append(grupo);

            const item = modelo.content.firstElementChild.cloneNode(true);
            item.querySelector("use").setAttribute("href", "#forma-" + marca.tipo);
            preencherNumero(item.querySelector("text"), numero, marca.tipo);
            item.querySelector("strong").textContent = marca.lugar;
            item.querySelector("small").textContent = marca.nome;
            const apagar = item.querySelector("button");
            apagar.setAttribute("aria-label", "Apagar marca " + numero);
            apagar.addEventListener("click", function () {
                marcas.splice(indice, 1);
                mudouMarcas();
            });
            lista.append(item);
        });
    }

    function limparAssinatura() {
        caneta.clearRect(0, 0, quadro.width, quadro.height);
        assinado = false;
        traco = null;
        aviso.textContent = "";
    }

    // Quem assinou concordou com as marcas daquele momento.
    function mudouMarcas() {
        if (assinado) {
            limparAssinatura();
            aviso.textContent = "As marcas mudaram. O cliente precisa assinar de novo.";
        }
        redesenhar();
    }

    carro.addEventListener("click", function (evento) {
        const parte = evento.target.closest("[data-lugar]");
        if (!parte) return;

        const ponto = new DOMPoint(evento.clientX, evento.clientY)
            .matrixTransform(carro.getScreenCTM().inverse());
        const tipo = document.querySelector("input[name=tipo]:checked");
        if (!tipo) {
            avisoTipo.textContent = "Escolha antes: risco, amassado ou quebrado.";
            return;
        }
        avisoTipo.textContent = "";

        marcas.push({
            tipo: tipo.value,
            nome: tipo.dataset.nome,
            lugar: parte.dataset.lugar,
            x: Math.round(ponto.x),
            y: Math.round(ponto.y)
        });
        mudouMarcas();
    });

    function posicao(evento) {
        const area = quadro.getBoundingClientRect();
        return [
            (evento.clientX - area.left - quadro.clientLeft) * quadro.width / quadro.clientWidth,
            (evento.clientY - area.top - quadro.clientTop) * quadro.height / quadro.clientHeight
        ];
    }

    quadro.addEventListener("pointerdown", function (evento) {
        if (traco !== null || evento.button !== 0) return;
        traco = evento.pointerId;
        quadro.setPointerCapture(traco);
        caneta.lineWidth = 4;
        caneta.lineCap = caneta.lineJoin = "round";
        caneta.strokeStyle = "#0b1f4d";
        caneta.beginPath();
        caneta.moveTo(...posicao(evento));
        aviso.textContent = "";
    });

    quadro.addEventListener("pointermove", function (evento) {
        if (evento.pointerId !== traco) return;
        caneta.lineTo(...posicao(evento));
        caneta.stroke();
        assinado = true;
    });

    function soltar(evento) {
        if (evento.pointerId === traco) traco = null;
    }
    quadro.addEventListener("pointerup", soltar);
    quadro.addEventListener("pointercancel", soltar);

    document.getElementById("limpar").addEventListener("click", limparAssinatura);

    // Cliente: a lista vem do cadastro conforme a pessoa digita, uma busca por pausa na digitação.
    const campoCliente = document.getElementById("cliente");
    const campoClienteId = document.getElementById("cliente-id");
    const opcoesCliente = document.getElementById("clientes");
    const avisoCliente = document.getElementById("aviso-cliente");
    let esperaCliente = null;
    let pedidoCliente = 0;

    // Só vale o cliente que está na lista: o Id dele segue no campo oculto.
    function escolherCliente() {
        const escolhido = Array.from(opcoesCliente.options).find(function (opcao) {
            return opcao.value === campoCliente.value;
        });
        campoClienteId.value = escolhido ? escolhido.dataset.id : "";
    }

    campoCliente.addEventListener("input", function () {
        escolherCliente();
        clearTimeout(esperaCliente);
        const termo = campoCliente.value.trim();
        if (campoClienteId.value || termo.length < 2) return;

        esperaCliente = setTimeout(function () {
            const pedido = ++pedidoCliente;
            fetch(campoCliente.dataset.busca + "?termo=" + encodeURIComponent(termo), { credentials: "same-origin" })
                .then(function (resposta) {
                    if (!resposta.ok) throw new Error("busca de clientes: " + resposta.status);
                    return resposta.json();
                })
                .then(function (clientes) {
                    if (pedido !== pedidoCliente) return; // já há uma busca mais nova
                    avisoCliente.hidden = true;
                    opcoesCliente.replaceChildren(...clientes.map(function (cliente) {
                        const opcao = document.createElement("option");
                        opcao.value = cliente.rotulo;
                        opcao.dataset.id = cliente.id;
                        return opcao;
                    }));
                    escolherCliente();
                })
                .catch(function () {
                    if (pedido === pedidoCliente) avisoCliente.hidden = false;
                });
        }, 300);
    });

    // Ao salvar, as marcas e a assinatura vão junto no formulário.
    const salvar = document.querySelector(".salvar");
    document.getElementById("chegada").addEventListener("submit", function () {
        salvar.disabled = true; // um clique duplo não grava duas vezes
        campoMarcas.value = JSON.stringify(marcas);
        campoAssinatura.value = assinado ? quadro.toDataURL("image/png") : "";
    });

    // Se o servidor recusou, a página volta com o que já tinha sido feito.
    if (campoMarcas.value) {
        JSON.parse(campoMarcas.value).forEach(function (marca) {
            const tipo = document.querySelector("input[name=tipo][value='" + marca.tipo + "']");
            marcas.push(Object.assign(marca, { nome: tipo.dataset.nome }));
        });
        redesenhar();
    }
    if (campoAssinatura.value.startsWith("data:image/png;base64,")) {
        assinado = true;
        const imagem = new Image();
        imagem.onload = function () {
            if (assinado) caneta.drawImage(imagem, 0, 0);
        };
        imagem.src = campoAssinatura.value;
    }
})();
