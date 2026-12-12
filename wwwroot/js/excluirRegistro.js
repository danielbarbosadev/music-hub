document.addEventListener("DOMContentLoaded", function () {

    // Aceita os dois IDs utilizados nas páginas
    const popupExcluir = document.querySelector(
        "#popup-excluir-registro, #popup-excluir-playlist"
    );

    const botoesExcluir = document.querySelectorAll(
        ".abrir-popup-excluir-registro"
    );

    // Aceita os dois IDs dos botões cancelar
    const cancelarExclusao = document.querySelector(
        "#cancelar-exclusao-registro, #cancelar-exclusao"
    );

    const inputId = document.getElementById(
        "id-registro-exclusao"
    );

    const nomeRegistro = document.getElementById(
        "nome-registro-exclusao"
    );

    if (
        !popupExcluir ||
        !cancelarExclusao ||
        !inputId ||
        !nomeRegistro ||
        botoesExcluir.length === 0
    ) {
        return;
    }

    // Abrir popup
    botoesExcluir.forEach(function (botao) {

        botao.addEventListener("click", function () {

            inputId.value = botao.dataset.id;

            nomeRegistro.textContent = botao.dataset.nome;

            popupExcluir.showModal();

        });

    });

    // Cancelar exclusão
    cancelarExclusao.addEventListener("click", function () {

        popupExcluir.close();

    });

});