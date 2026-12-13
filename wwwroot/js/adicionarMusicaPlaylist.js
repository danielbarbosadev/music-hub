const popupPlaylist = document.getElementById("popup-playlist");
const botoesAbrirPopUp = document.querySelectorAll(".botao-adicionar-musica");
const botaoFecharPopUp = document.getElementById("btnFechar");
const botoesPlaylist = popupPlaylist.querySelectorAll("[data-id-playlist]");
const textoMusica = popupPlaylist.querySelector("[data-popup-musica]");
const textoStatus = popupPlaylist.querySelector("[data-popup-status]");

// Guarda qual música foi clicada, para saber o que salvar quando escolherem a playlist
let idMusicaSelecionada = null;

botoesAbrirPopUp.forEach((botao) => {
    botao.addEventListener("click", () => {
        idMusicaSelecionada = botao.dataset.idMusica;
        textoMusica.textContent = botao.dataset.nomeMusica;
        textoStatus.textContent = "";
        popupPlaylist.showModal();
    });
});

botoesPlaylist.forEach((botao) => {
    botao.addEventListener("click", async () => {
        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        // Os dados vão no corpo do POST com os mesmos nomes dos parâmetros da action
        const dados = new FormData();
        dados.append("idPlaylist", botao.dataset.idPlaylist);
        dados.append("idMusica", idMusicaSelecionada);

        botao.disabled = true;

        try {
            const resposta = await fetch(popupPlaylist.dataset.url, {
                method: "POST",
                headers: { "RequestVerificationToken": token },
                body: dados
            });

            const { mensagem } = await resposta.json();
            textoStatus.textContent = mensagem;

            if (resposta.ok) {
                setTimeout(() => popupPlaylist.close(), 1000);
            }
        } catch (erro) {
            console.error("Não foi possível adicionar a música.", erro);
            textoStatus.textContent = "Erro ao adicionar a música. Tente novamente.";
        } finally {
            botao.disabled = false;
        }
    });
});

botaoFecharPopUp.addEventListener("click", () => {
    popupPlaylist.close();
});
