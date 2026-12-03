const listaFaixas = document.querySelector("[data-lista-faixas]");

if (listaFaixas) {
    const filtro = listaFaixas.querySelector('input[type="search"]');
    const status = listaFaixas.querySelector("[data-filtro-status]");
    const vazio = listaFaixas.querySelector("[data-filtro-vazio]");
    const faixas = Array.from(listaFaixas.querySelectorAll(".faixa"), (linha) => ({
        linha,
        titulo: normalizar(linha.querySelector("a").textContent),
    }));

    function filtrarFaixas() {
        const termo = normalizar(filtro.value);
        let visiveis = 0;

        for (const { linha, titulo } of faixas) {
            const corresponde = titulo.includes(termo);
            linha.hidden = !corresponde;
            visiveis += Number(corresponde);
        }

        vazio.hidden = visiveis > 0;
        if (visiveis === 0) {
            status.textContent = "Nenhuma faixa encontrada.";
        } else {
            status.textContent = visiveis === 1 ? "1 faixa encontrada." : visiveis + " faixas encontradas.";
        }
    }

    filtro.addEventListener("input", filtrarFaixas);
    window.addEventListener("pageshow", filtrarFaixas);
    filtro.closest(".filtro-faixas").hidden = false;
}

function normalizar(texto) {
    return texto.normalize("NFD").replace(/\p{M}/gu, "").toLocaleLowerCase("pt-BR").trim();
}
