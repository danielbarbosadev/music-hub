const campoFoto = document.getElementById("Foto");
const previewFoto = document.getElementById("preview-foto");
const fotoInicial = previewFoto.src;

campoFoto.addEventListener("change", () => {
    const arquivo = campoFoto.files[0];
    // Sem arquivo, volta para a foto padrão (que outra página pode definir em data-foto-padrao)
    previewFoto.src = previewFoto.dataset.fotoPadrao || fotoInicial;

    if (arquivo) {
        const leitor = new FileReader();

        leitor.addEventListener("load", () => {
            if (campoFoto.files[0] === arquivo) {
                previewFoto.src = leitor.result;
            }
        });

        leitor.readAsDataURL(arquivo);
    }
});
