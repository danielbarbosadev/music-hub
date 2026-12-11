using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using music_hub.Data;
using music_hub.Models;

namespace music_hub.Controllers
{
    public class MusicaController : Controller
    {
        private readonly MusicHubContext _context;

        public MusicaController(MusicHubContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            await CarregarListasAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(Musica musica)
        {
            ModelState.Remove(nameof(musica.IdArtistaNavigation));

            if (string.IsNullOrWhiteSpace(musica.NomeMusica))
            {
                ModelState.AddModelError(
                    nameof(musica.NomeMusica),
                    "Informe o nome da música.");
            }

            if (string.IsNullOrWhiteSpace(musica.CaminhoFoto))
            {
                ModelState.AddModelError(
                    nameof(musica.CaminhoFoto),
                    "Informe o caminho da foto.");
            }

            if (musica.DataLancamento == default)
            {
                ModelState.AddModelError(
                    nameof(musica.DataLancamento),
                    "Informe a data de lançamento.");
            }

            if (string.IsNullOrWhiteSpace(musica.CaminhoAudio))
            {
                ModelState.AddModelError(
                    nameof(musica.CaminhoAudio),
                    "Informe o link do Spotify.");
            }
            else if (!Uri.TryCreate(
                musica.CaminhoAudio,
                UriKind.Absolute,
                out Uri? link) ||
                link.Scheme != Uri.UriSchemeHttps ||
                link.Host != "open.spotify.com")
            {
                ModelState.AddModelError(
                    nameof(musica.CaminhoAudio),
                    "Informe um link válido do Spotify.");
            }

            bool artistaExiste = await _context.Artista
                .AnyAsync(a => a.IdArtista == musica.IdArtista);

            if (!artistaExiste)
            {
                ModelState.AddModelError(
                    nameof(musica.IdArtista),
                    "Selecione um artista válido.");
            }

            if (musica.IdAlbum.HasValue)
            {
                bool albumValido = await _context.Album
                    .AnyAsync(a =>
                        a.IdAlbum == musica.IdAlbum &&
                        a.IdArtista == musica.IdArtista);

                if (!albumValido)
                {
                    ModelState.AddModelError(
                        nameof(musica.IdAlbum),
                        "O álbum selecionado não pertence ao artista escolhido.");
                }
            }

            if (!ModelState.IsValid)
            {
                await CarregarListasAsync(
                    musica.IdArtista,
                    musica.IdAlbum);

                return View(musica);
            }

            _context.Musica.Add(musica);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Música cadastrada com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }

        [HttpGet]
        public async Task<IActionResult> Excluir()
        {
            List<Musica> musicas = await _context.Musica
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.Album)
                .OrderBy(m => m.NomeMusica)
                .ToListAsync();

            return View(musicas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var musica = await _context.Musica
                .Include(m => m.MusicaPlaylist)
                .Include(m => m.IdOuvinte)
                .FirstOrDefaultAsync(m => m.IdMusica == id);

            if (musica == null)
            {
                return NotFound();
            }

            _context.MusicaPlaylist.RemoveRange(musica.MusicaPlaylist);

            musica.IdOuvinte.Clear();

            _context.Musica.Remove(musica);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Música excluída com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }

        private async Task CarregarListasAsync(
            int? artistaSelecionado = null,
            int? albumSelecionado = null)
        {
            var artistas = await _context.Artista
                .OrderBy(a => a.Nome)
                .ToListAsync();

            var albuns = await _context.Album
                .OrderBy(a => a.NomeAlbum)
                .ToListAsync();

            ViewBag.Artistas = new SelectList(
                artistas,
                "IdArtista",
                "Nome",
                artistaSelecionado);

            ViewBag.Albuns = new SelectList(
                albuns,
                "IdAlbum",
                "NomeAlbum",
                albumSelecionado);
        }
    }
}