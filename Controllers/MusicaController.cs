using System.Security.Claims;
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
        private readonly IWebHostEnvironment _environment;

        public MusicaController(MusicHubContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // EXIBIR PÁGINA INICIAL
        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpGet("/Musica/{id:int}")]
        public async Task<IActionResult> Index(int id)
        {
            var musica = await _context.Musica
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.IdCategoriaNavigation)
                .Include(m => m.Album)
                .FirstOrDefaultAsync(m => m.IdMusica == id);

            if (musica == null)
            {
                return NotFound();
            }

            var idOuvinte = ObterIdUsuarioLogado();

            ViewBag.Favoritado = idOuvinte.HasValue &&
                await _context.Ouvinte.AnyAsync(o =>
                    o.IdOuvinte == idOuvinte.Value &&
                    o.IdMusica.Any(m => m.IdMusica == id));

            // Playlists do usuário para o popup de "adicionar música à playlist"
            ViewBag.Playlists = await _context.Playlist
                .Where(p => p.IdOuvinte == idOuvinte && !p.ExcluirPlaylist)
                .OrderBy(p => p.Nome)
                .Select(p => new PlaylistOpcaoViewModel
                {
                    IdPlaylist = p.IdPlaylist,
                    Nome = p.Nome
                })
                .ToListAsync();

            return View(musica);
        }

        // CADASTRAR MÚSICA

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            await CarregarListasAsync();

            return View();
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar([Bind("NomeMusica,IdArtista,IdAlbum,IdCategoria,DataLancamento,CaminhoAudio")] Musica musica, IFormFile? foto)
        {

            ModelState.Remove(nameof(musica.IdArtistaNavigation));
            ModelState.Remove(nameof(musica.IdCategoriaNavigation));

            // Validar nome da música

            if (string.IsNullOrWhiteSpace(musica.NomeMusica))
            {
                ModelState.AddModelError(
                    nameof(musica.NomeMusica),
                    "Informe o nome da música.");
            }

            // A foto é opcional: sem upload, a música herda a capa do álbum ou a foto do artista
            var erroFoto = FotoUpload.Validar(foto);
            if (erroFoto != null)
            {
                ModelState.AddModelError(nameof(foto), erroFoto);
            }

            // Validar data de lançamento

            if (!musica.DataLancamento.HasValue || musica.DataLancamento.Value == default)
            {
                ModelState.AddModelError(
                    nameof(musica.DataLancamento),
                    "Informe a data de lançamento.");
            }

            // Validar link do Spotify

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

            // Verificar se o artista existe

            bool artistaExiste = await _context.Artista
                .AnyAsync(a => a.IdArtista == musica.IdArtista);

            if (!artistaExiste)
            {
                ModelState.AddModelError(
                    nameof(musica.IdArtista),
                    "Selecione um artista válido.");
            }

            // Verificar se a categoria existe

            bool categoriaExiste = await _context.Categoria
                .AnyAsync(c => c.IdCategoria == musica.IdCategoria);

            if (!categoriaExiste)
            {
                ModelState.AddModelError(
                    nameof(musica.IdCategoria),
                    "Selecione uma categoria válida.");
            }

            // Verificar se o álbum pertence ao artista

            if (musica.IdAlbum.HasValue)
            {
                bool albumValido = await _context.Album.AnyAsync(a =>
                    a.IdAlbum == musica.IdAlbum &&
                    a.IdArtista == musica.IdArtista);

                if (!albumValido)
                {
                    ModelState.AddModelError(
                        nameof(musica.IdAlbum),
                        "O álbum selecionado não pertence ao artista escolhido.");
                }
            }

            // Verificar se existem erros

            if (!ModelState.IsValid)
            {
                await CarregarListasAsync(
                    musica.IdArtista,
                    musica.IdAlbum,
                    musica.IdCategoria);

                return View(musica);
            }

            // Definir foto padrão: capa do álbum ou, se não houver, foto do artista

            string? fotoPadrao = null;

            if (musica.IdAlbum.HasValue)
            {
                fotoPadrao = await _context.Album
                    .Where(a => a.IdAlbum == musica.IdAlbum)
                    .Select(a => a.CaminhoFoto)
                    .FirstOrDefaultAsync();
            }

            if (string.IsNullOrWhiteSpace(fotoPadrao))
            {
                fotoPadrao = await _context.Artista
                    .Where(a => a.IdArtista == musica.IdArtista)
                    .Select(a => a.CaminhoFoto)
                    .FirstOrDefaultAsync();
            }

            // Salvar música no banco (a foto enviada tem prioridade sobre a padrão)

            _context.Musica.Add(musica);
            await FotoUpload.SalvarCadastroAsync(
                _context, foto, _environment, "Musicas", caminho => musica.CaminhoFoto = caminho ?? fotoPadrao);

            TempData["Mensagem"] =
                "Música cadastrada com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }


        // EXIBIR MÚSICAS PARA EXCLUSÃO

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Excluir()
        {
            List<Musica> musicas = await _context.Musica
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.IdCategoriaNavigation)
                .Include(m => m.Album)
                .OrderBy(m => m.NomeMusica)
                .ToListAsync();

            return View(musicas);
        }


        // EXCLUIR MÚSICA


        // EXCLUIR MÚSICA

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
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

            // Remover vínculos com playlists
            _context.MusicaPlaylist.RemoveRange(musica.MusicaPlaylist);

            // Remover vínculos com favoritos
            musica.IdOuvinte.Clear();

            // Remover música
            _context.Musica.Remove(musica);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Música excluída com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }


        // CARREGAR ARTISTAS, ÁLBUNS E CATEGORIAS NOS SELECTS

        private async Task CarregarListasAsync(
            int? artistaSelecionado = null,
            int? albumSelecionado = null,
            int? categoriaSelecionada = null)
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

            var categorias = await _context.Categoria
                .OrderBy(c => c.Nome)
                .ToListAsync();

            ViewBag.Categorias = new SelectList(
                categorias,
                "IdCategoria",
                "Nome",
                categoriaSelecionada);

            // Dados por id, usados pelo JavaScript da página de cadastro:
            // foto do artista para a prévia; foto, artista e data do álbum
            // para a prévia, o filtro de álbuns e o preenchimento da data
            ViewBag.FotosArtistas = artistas.ToDictionary(a => a.IdArtista, a => a.CaminhoFoto);
            ViewBag.DadosAlbuns = albuns.ToDictionary(a => a.IdAlbum, a => new
            {
                foto = a.CaminhoFoto,
                artista = a.IdArtista,
                data = a.DataLancamento?.ToString("yyyy-MM-dd")
            });
        }

        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Favoritar(int id)
        {
            var idOuvinte = ObterIdUsuarioLogado();
            if (idOuvinte is null)
                return Unauthorized(new { mensagem = "Faça login para favoritar álbuns." });

            var ouvinte = await _context.Ouvinte
                .Include(o => o.IdMusica.Where(a => a.IdMusica == id))
                .FirstOrDefaultAsync(o => o.IdOuvinte == idOuvinte);

            // Só ouvintes têm favoritos (FAVORITO_ALBUM referencia OUVINTE).
            if (ouvinte is null)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { mensagem = "Apenas ouvintes podem favoritar músicas." });

            var favorito = ouvinte.IdMusica.FirstOrDefault();
            bool favoritado;

            if (favorito is not null)
            {
                ouvinte.IdMusica.Remove(favorito);   // DELETE em FAVORITO_ALBUM
                favoritado = false;
            }
            else
            {
                var musica = await _context.Musica.FindAsync(id);
                if (musica is null)
                    return NotFound();

                ouvinte.IdMusica.Add(musica);         // INSERT em FAVORITO_ALBUM
                favoritado = true;
            }

            await _context.SaveChangesAsync();
            return Json(new { favoritado });
        }

        private int? ObterIdUsuarioLogado()
        {
            var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(valor, out var id) ? id : null;
        }
    }
}
