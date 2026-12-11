const botaoOlho = document.querySelector("[data-alternar-senha]");

if (botaoOlho) {
    const campoSenha = document.getElementById(botaoOlho.getAttribute("aria-controls"));

    if (campoSenha) {
        botaoOlho.hidden = false;

        botaoOlho.addEventListener("click", () => {
            const mostrarSenha = campoSenha.type === "password";

            campoSenha.type = mostrarSenha ? "text" : "password";
            botaoOlho.setAttribute("aria-pressed", String(mostrarSenha));
        });
    }
}
