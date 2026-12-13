const formulario = document.getElementById("cadastro");
const passo1 = document.getElementById("passo1");
const passo2 = document.getElementById("passo2");
const continuar = document.getElementById("continuar");
const voltar = document.getElementById("voltar");
const senha = document.getElementById("Senha");

passo2.hidden = true;
continuar.hidden = false;
voltar.hidden = false;

function avancar() {
    for (const campo of passo1.querySelectorAll("input")) {
        if (!campo.reportValidity()) return;
    }

    passo1.hidden = true;
    passo2.hidden = false;
    document.getElementById("Nome").focus();
}

continuar.addEventListener("click", avancar);
passo1.addEventListener("keydown", (evento) => {
    if (evento.key === "Enter" && evento.target.matches("input")) {
        evento.preventDefault();
        avancar();
    }
});

voltar.addEventListener("click", () => {
    passo2.hidden = true;
    passo1.hidden = false;
    document.getElementById("Email").focus();
});

document.querySelectorAll("#cadastro [data-valmsg-for]").forEach((mensagem) => {
    const nomeCampo = mensagem.getAttribute("data-valmsg-for");
    const campo = document.getElementById("cadastro").elements.namedItem(nomeCampo);

    if (campo) {
        campo.addEventListener("input", () => {
            mensagem.textContent = "";
        });
    }
});