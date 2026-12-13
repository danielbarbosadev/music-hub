const popupExcluir = document.getElementById("popup-excluir-playlist");

const abrirPopupExcluir = document.getElementById("abrir-popup-excluir");

const cancelarExclusao = document.getElementById("cancelar-exclusao");

if (popupExcluir && abrirPopupExcluir && cancelarExclusao) {

    abrirPopupExcluir.addEventListener("click", function () {
        popupExcluir.showModal();
    });

    cancelarExclusao.addEventListener("click", function () {
        popupExcluir.close();
    });

}