const formulario = document.querySelector("[data-formulario-demonstracao]");

if (formulario) {
    formulario.addEventListener("submit", (event) => {
        event.preventDefault();
        formulario.reset();
        window.location.assign(formulario.action);
    });

    formulario.querySelector('button[type="submit"]').disabled = false;
}

const alternarSenha = document.querySelector("[data-alternar-senha]");

if (alternarSenha) {
    const senha = document.getElementById(alternarSenha.getAttribute("aria-controls"));

    alternarSenha.addEventListener("click", () => {
        const mostrar = senha.type === "password";
        senha.type = mostrar ? "text" : "password";
        alternarSenha.setAttribute("aria-pressed", String(mostrar));
    });

    alternarSenha.hidden = false;
}
