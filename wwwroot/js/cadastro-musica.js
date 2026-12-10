// Comportamentos do cadastro de música:
// 1. Filtra os álbuns para mostrar só os do artista selecionado.
// 2. Preenche a data de lançamento com a do álbum escolhido.
// 3. Atualiza a prévia da foto. Prioridade: foto enviada > capa do álbum > foto do artista > imagem padrão.
const selectArtista = document.getElementById("IdArtista");
const selectAlbum = document.getElementById("IdAlbum");
const inputData = document.getElementById("DataLancamento");
const inputFoto = document.getElementById("Foto");
const preview = document.getElementById("preview-foto");

const fotosArtistas = JSON.parse(selectArtista.dataset.fotos || "{}");
const dadosAlbuns = JSON.parse(selectAlbum.dataset.albuns || "{}");
const imagemPadrao = preview.src;

// Guarda todas as opções de álbum (menos "Nenhum álbum") para recriar a lista a cada troca de artista
const opcaoNenhum = selectAlbum.options[0];
const todasOpcoesAlbum = Array.from(selectAlbum.options).slice(1);

function filtrarAlbuns() {
    const artista = selectArtista.value;
    const albumAtual = selectAlbum.value;

    selectAlbum.replaceChildren(opcaoNenhum);

    for (const opcao of todasOpcoesAlbum) {
        const album = dadosAlbuns[opcao.value];
        if (artista !== "" && album && String(album.artista) === artista) {
            selectAlbum.appendChild(opcao);
        }
    }

    // Se o álbum escolhido não é do novo artista, volta para "Nenhum álbum"
    selectAlbum.value = albumAtual;
    if (selectAlbum.value !== albumAtual) {
        selectAlbum.value = "";
    }

    // Sem artista não há álbum para escolher
    selectAlbum.disabled = artista === "";
}

function preencherData() {
    const album = dadosAlbuns[selectAlbum.value];
    if (album && album.data) {
        inputData.value = album.data;
    }
}

function atualizarFoto() {
    const album = dadosAlbuns[selectAlbum.value];
    const foto = (album && album.foto) || fotosArtistas[selectArtista.value] || imagemPadrao;

    // Guarda a foto padrão para o preview-foto.js usar quando o arquivo for removido
    preview.dataset.fotoPadrao = foto;

    // Só troca a imagem se o usuário não escolheu um arquivo próprio
    if (inputFoto.files.length === 0) {
        preview.src = foto;
    }
}

selectArtista.addEventListener("change", () => {
    filtrarAlbuns();
    atualizarFoto();
});

selectAlbum.addEventListener("change", () => {
    preencherData();
    atualizarFoto();
});

// Ao carregar (ex.: formulário voltou com erro), filtra e ajusta a foto,
// mas não mexe na data que o usuário já digitou
filtrarAlbuns();
atualizarFoto();
