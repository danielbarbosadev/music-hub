
const botaoPerfil = document.getElementById("botaoMenuPerfil");
const opcoesPerfil = document.getElementById("opcoesPerfil");

if (botaoPerfil && opcoesPerfil) {

    botaoPerfil.addEventListener("click", function () {
        const estaAberto = !opcoesPerfil.hidden;

        opcoesPerfil.hidden = estaAberto;

        botaoPerfil.setAttribute(
            "aria-expanded",
            String(!estaAberto)
        );
    });

    // Fecha ao clicar fora do menu
    document.addEventListener("click", function (evento) {
        if (!evento.target.closest(".menu-perfil")) {
            opcoesPerfil.hidden = true;
            botaoPerfil.setAttribute("aria-expanded", "false");
        }
    });

    // Fecha ao pressionar ESC
    document.addEventListener("keydown", function (evento) {
        if (evento.key === "Escape") {
            opcoesPerfil.hidden = true;
            botaoPerfil.setAttribute("aria-expanded", "false");
        }
    });
}
