const resultados = Array.from(document.querySelectorAll(".resultado-busca"));
const busca = document.getElementById("busca");
const mensagemVazia = document.getElementById("mensagem-vazia");
const botaoAnterior = document.getElementById("pagina-anterior");
const botaoProximo = document.getElementById("proxima-pagina");
const numeroPagina = document.getElementById("pagina-atual");
const informacaoPaginacao = document.getElementById("informacao-paginacao");

const resultadosPorPagina = 5;
let paginaAtual = 1;
let resultadosFiltrados = resultados;

// Permite que "musica" encontre "Música" e "joao" encontre "João".
function normalizar(texto) {
    return texto.trim().toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
}

function atualizarPaginacao() {
    const total = resultadosFiltrados.length;
    const inicio = (paginaAtual - 1) * resultadosPorPagina;
    const visiveis = resultadosFiltrados.slice(inicio, inicio + resultadosPorPagina);

    resultados.forEach(item => item.hidden = true);
    visiveis.forEach(item => item.hidden = false);

    mensagemVazia.hidden = total > 0;
    numeroPagina.textContent = paginaAtual;
    informacaoPaginacao.textContent = `Mostrando ${visiveis.length} de ${total} resultados`;

    botaoAnterior.disabled = paginaAtual <= 1;
    botaoProximo.disabled = inicio + resultadosPorPagina >= total;
}

busca.addEventListener("input", () => {
    const termo = normalizar(busca.value);

    resultadosFiltrados = resultados.filter(item =>
        normalizar(item.dataset.busca).includes(termo)
    );

    paginaAtual = 1;
    atualizarPaginacao();
});

botaoAnterior.addEventListener("click", () => {
    paginaAtual--;
    atualizarPaginacao();
});

botaoProximo.addEventListener("click", () => {
    paginaAtual++;
    atualizarPaginacao();
});

atualizarPaginacao();