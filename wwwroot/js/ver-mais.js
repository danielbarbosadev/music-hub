const quantidadePorClique = 4;

document.querySelectorAll("[data-ver-mais]").forEach((botao) => {
    const lista = document.getElementById(botao.getAttribute("aria-controls"));
    const cartoes = Array.from(lista.querySelectorAll(".cartao-midia"));
    const textoVerMais = botao.textContent.trim();
    const textoVerMenos = textoVerMais.replace("Ver mais", "Ver menos");

    let visiveis = quantidadePorClique;

    function atualizarLista() {
        cartoes.forEach((cartao, indice) => {
            cartao.hidden = indice >= visiveis;
        });

        const mostrandoTodos = visiveis >= cartoes.length;
        botao.textContent = mostrandoTodos ? textoVerMenos : textoVerMais;
        botao.hidden = cartoes.length <= quantidadePorClique;
    }

    botao.addEventListener("click", () => {
        if (visiveis >= cartoes.length) {
            visiveis = quantidadePorClique;
        } else {
            visiveis += quantidadePorClique;
        }

        atualizarLista();
    });

    atualizarLista();
});