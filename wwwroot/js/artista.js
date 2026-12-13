document.addEventListener("DOMContentLoaded", function () {

    const botao = document.getElementById(
        "botao-ver-mais-musicas"
    );

    const musicasExtras = document.querySelectorAll(
        "#lista-musicas-artista [data-musica-extra='true']"
    );

    if (!botao || musicasExtras.length === 0) {
        return;
    }

    let expandido = false;

    botao.addEventListener("click", function () {

        expandido = !expandido;

        musicasExtras.forEach(function (musica) {
            musica.hidden = !expandido;
        });

        botao.textContent = expandido
            ? "Ver menos"
            : "Ver mais";

        botao.setAttribute(
            "aria-expanded",
            expandido.toString()
        );

    });

});