const painelSpotify = document.getElementById("adicionar-faixas");
const consultaSpotify = document.getElementById("consulta-spotify");

if (painelSpotify && consultaSpotify) {
    const resultados = document.getElementById("resultados-spotify");
    const estadoBusca = painelSpotify.querySelector("[data-spotify-busca-status]");
    const estadoEdicao = painelSpotify.querySelector("[data-spotify-adicionar-status]");
    const modeloResultado = painelSpotify.querySelector("[data-modelo-resultado-spotify]");
    const modeloFaixa = document.querySelector("[data-modelo-faixa-playlist]");
    const lista = document.getElementById("faixas");
    const contagem = document.querySelector("[data-contagem-faixas]");
    const playlistVazia = document.querySelector("[data-playlist-vazia]");
    const token = painelSpotify.querySelector('input[name="__RequestVerificationToken"]').value;

    const presentes = new Set(Array.from(lista.querySelectorAll("[data-spotify-id]"), (linha) => linha.dataset.spotifyId));
    let atrasoBusca;
    let buscaAtual;
    let adicionando = null;
    let aguardarAte = 0;

    consultaSpotify.addEventListener("input", () => {
        clearTimeout(atrasoBusca);
        buscaAtual?.abort();
        resultados.replaceChildren();

        const termo = consultaSpotify.value.trim();
        if (termo.length < 2) {
            estadoBusca.textContent = "Digite pelo menos 2 caracteres para buscar.";
            return;
        }

        estadoBusca.textContent = "Buscando no Spotify…";
        buscaAtual = new AbortController();
        const { signal } = buscaAtual;
        atrasoBusca = setTimeout(() => buscar(termo, signal), 300);
    });

    async function buscar(termo, signal) {
        const url = new URL(painelSpotify.dataset.buscar, window.location.href);
        url.searchParams.set("q", termo);

        try {
            const faixas = await solicitar(url, { signal });
            if (signal.aborted) return;

            resultados.replaceChildren(...faixas.map(criarResultado));
            atualizarBotoes();
            estadoBusca.textContent = faixas.length === 0
                ? "Nenhuma música encontrada. Tente outro título ou artista."
                : faixas.length === 1 ? "1 música encontrada." : `${faixas.length} músicas encontradas.`;
        } catch (erro) {
            if (!signal.aborted) estadoBusca.textContent = erro.message;
        }
    }

    function criarResultado(faixa) {
        const linha = modeloResultado.content.firstElementChild.cloneNode(true);
        const link = linha.querySelector("a");
        link.href = faixa.link;
        link.title = "Abrir faixa no Spotify";
        linha.querySelector("strong").textContent = faixa.nome;
        linha.querySelector(".spotify-resultado-info span").textContent =
            [faixa.artista, faixa.album].filter(Boolean).join(" · ");

        const capa = linha.querySelector("img");
        if (faixa.capa) {
            const imagemPadrao = capa.src;
            capa.addEventListener("error", () => { capa.src = imagemPadrao; }, { once: true });
            capa.src = faixa.capa;
        }

        const botao = linha.querySelector("button");
        botao.dataset.id = faixa.id;
        botao.dataset.nome = faixa.nome;
        botao.addEventListener("click", () => adicionar(faixa));
        return linha;
    }

    async function adicionar(faixa) {
        if (adicionando || presentes.has(faixa.id)) return;

        adicionando = faixa.id;
        estadoEdicao.textContent = "Adicionando à playlist…";
        atualizarBotoes();

        try {
            const resposta = await solicitar(painelSpotify.dataset.adicionar, {
                method: "POST",
                body: new URLSearchParams({
                    spotifyId: faixa.id,
                    __RequestVerificationToken: token,
                }),
            });

            atualizarPlaylist(resposta.faixas);
            presentes.add(faixa.id);
            estadoEdicao.textContent = resposta.adicionada
                ? `“${faixa.nome}” foi adicionada à playlist.`
                : `“${faixa.nome}” já está na playlist.`;
        } catch (erro) {
            estadoEdicao.textContent = erro.message;
        } finally {
            adicionando = null;
            atualizarBotoes();
        }
    }

    function atualizarPlaylist(faixas) {
        const linhas = document.createDocumentFragment();
        presentes.clear();

        for (const faixa of faixas) {
            const linha = modeloFaixa.content.firstElementChild.cloneNode(true);
            const link = linha.querySelector("a");
            linha.querySelector(".faixa-numero").textContent = `${faixa.posicao}.`;
            if (faixa.linkSpotify) {
                link.href = faixa.linkSpotify;
                link.textContent = faixa.nomeMusica;
            } else {
                const titulo = document.createElement("span");
                titulo.textContent = faixa.nomeMusica;
                link.replaceWith(titulo);
            }

            if (faixa.spotifyId) {
                linha.dataset.spotifyId = faixa.spotifyId;
                presentes.add(faixa.spotifyId);
            } else {
                linha.querySelector("img").remove();
            }

            linhas.append(linha);
        }

        lista.replaceChildren(linhas);
        contagem.textContent = faixas.length === 1 ? "1 música" : `${faixas.length} músicas`;
        playlistVazia.hidden = faixas.length > 0;
    }

    function atualizarBotoes() {
        for (const botao of resultados.querySelectorAll("button[data-id]")) {
            const presente = presentes.has(botao.dataset.id);
            const aguardando = adicionando === botao.dataset.id;
            const texto = presente ? "Na playlist" : aguardando ? "Adicionando" : "Adicionar";
            botao.setAttribute("aria-disabled", String(presente || adicionando !== null));
            botao.setAttribute("aria-label", `${texto}: ${botao.dataset.nome}`);
            botao.title = texto;
            botao.querySelector("img").hidden = presente || aguardando;
            const icone = botao.querySelector("span");
            icone.hidden = !presente && !aguardando;
            icone.textContent = presente ? "✓" : "…";
        }
    }

    async function solicitar(url, opcoes) {
        if (Date.now() < aguardarAte)
            throw new Error("Aguarde antes de consultar o Spotify novamente.");

        let resposta;
        try {
            resposta = await fetch(url, opcoes);
        } catch (erro) {
            if (erro.name === "AbortError") throw erro;
            throw new Error("Não foi possível conectar ao MusicHub. Tente novamente.");
        }

        const dados = await resposta.json().catch(() => null);
        if (resposta.status === 429) {
            const segundos = Number(resposta.headers.get("Retry-After")) || 5;
            aguardarAte = Date.now() + segundos * 1000;
        }
        if (!resposta.ok || dados === null) {
            const mensagem = resposta.status === 400
                ? "Atualize a página e tente novamente."
                : "Não foi possível concluir a operação. Tente novamente.";
            throw new Error(dados?.mensagem ?? mensagem);
        }

        return dados;
    }
}