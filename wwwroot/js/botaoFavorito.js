document.querySelectorAll('[data-favoritar-album]').forEach((botao) => {
  const img = botao.querySelector('img');

  const aplicarEstado = (favoritado) => {
    botao.classList.toggle('favoritado', favoritado);
    botao.setAttribute('aria-pressed', favoritado);
    botao.setAttribute('aria-label', favoritado ? 'Desfavoritar álbum' : 'Favoritar álbum');
    img.src = favoritado ? '/imgs/favorite-icon-filled.svg' : '/imgs/favorite-icon.svg';
  };

  botao.addEventListener('click', async () => {
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    botao.disabled = true;

    try {
      const resposta = await fetch(botao.dataset.url, {
        method: 'POST',
        headers: { 'RequestVerificationToken': token },
      });

      if (resposta.status === 401 || resposta.status === 403) {
        const { mensagem } = await resposta.json();
        alert(mensagem);
        return;
      }
      if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);

      const { favoritado } = await resposta.json();
      aplicarEstado(favoritado);
    } catch (erro) {
      console.error('Não foi possível favoritar o álbum.', erro);
    } finally {
      botao.disabled = false;
    }
  });
});
