using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using music_hub.Data;
using music_hub.Models;

namespace music_hub.Controllers
{
    public class AlbumController : Controller
    {
        private readonly MusicHubContext _context;
        private readonly IWebHostEnvironment _environment;

        public AlbumController(MusicHubContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpGet]
        public async Task<IActionResult> Detalhes(int id)
        {
            var album = await _context.Album
                .Where(a => a.IdAlbum == id)
                .Select(a => new
                {
                    a.NomeAlbum,
                    a.CaminhoFoto,
                    NomeArtista = a.IdArtistaNavigation.Nome,
                    NomeCategoria = a.IdCategoriaNavigation.Nome
                })
                .FirstOrDefaultAsync();

            if (album is null)
                return NotFound();

            var musicas = await _context.Musica
                .Where(m => m.IdAlbum == id)
                .OrderBy(m => m.IdMusica)
                .ToListAsync();

            var faixas = musicas.Select((musica, indice) => new FaixaViewModel
            {
                IdMusica = musica.IdMusica,
                Posicao = indice + 1,
                NomeMusica = musica.NomeMusica,
                LinkSpotify = musica.CaminhoAudio
            }).ToList();

            var idOuvinte = ObterIdUsuarioLogado();
            var favoritado = idOuvinte is not null && await _context.Ouvinte
                .AnyAsync(o => o.IdOuvinte == idOuvinte && o.IdAlbum.Any(a => a.IdAlbum == id));

            // Playlists do usuário para o popup de "adicionar música à playlist"
            var playlists = await _context.Playlist
                .Where(p => p.IdOuvinte == idOuvinte && !p.ExcluirPlaylist)
                .OrderBy(p => p.Nome)
                .Select(p => new PlaylistOpcaoViewModel
                {
                    IdPlaylist = p.IdPlaylist,
                    Nome = p.Nome
                })
                .ToListAsync();

            return View(new AlbumDetalhesViewModel
            {
                IdAlbum = id,
                NomeAlbum = album.NomeAlbum,
                NomeArtista = album.NomeArtista,
                NomeCategoria = album.NomeCategoria,
                CaminhoFoto = album.CaminhoFoto ?? string.Empty,
                Favoritado = favoritado,
                Faixas = faixas,
                Playlists = playlists
            });
        }

        // Alterna o favorito: se o álbum já está nos favoritos, remove; senão, adiciona.
        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Favoritar(int id)
        {
            var idOuvinte = ObterIdUsuarioLogado();
            if (idOuvinte is null)
                return Unauthorized(new { mensagem = "Faça login para favoritar álbuns." });

            var ouvinte = await _context.Ouvinte
                .Include(o => o.IdAlbum.Where(a => a.IdAlbum == id))
                .FirstOrDefaultAsync(o => o.IdOuvinte == idOuvinte);

            // Só ouvintes têm favoritos (FAVORITO_ALBUM referencia OUVINTE).
            if (ouvinte is null)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { mensagem = "Apenas ouvintes podem favoritar álbuns." });

            var favorito = ouvinte.IdAlbum.FirstOrDefault();
            bool favoritado;

            if (favorito is not null)
            {
                ouvinte.IdAlbum.Remove(favorito);   // DELETE em FAVORITO_ALBUM
                favoritado = false;
            }
            else
            {
                var album = await _context.Album.FindAsync(id);
                if (album is null)
                    return NotFound();

                ouvinte.IdAlbum.Add(album);         // INSERT em FAVORITO_ALBUM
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

        // CADASTRAR ÁLBUM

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
        public async Task<IActionResult> Cadastrar([Bind("NomeAlbum,IdArtista,IdCategoria,DataLancamento")] Album album, IFormFile? foto)
        {
            ModelState.Remove(nameof(album.IdArtistaNavigation));
            ModelState.Remove(nameof(album.IdCategoriaNavigation));

            // Validar nome do álbum
            if (string.IsNullOrWhiteSpace(album.NomeAlbum))
            {
                ModelState.AddModelError(
                    nameof(album.NomeAlbum),
                    "Informe o nome do álbum.");
            }

            var erroFoto = FotoUpload.Validar(foto, obrigatoria: true);
            if (erroFoto != null)
            {
                ModelState.AddModelError(nameof(foto), erroFoto);
            }

            // Validar data de lançamento
            if (!album.DataLancamento.HasValue || album.DataLancamento.Value == default)
            {
                ModelState.AddModelError(
                    nameof(album.DataLancamento),
                    "Informe a data de lançamento.");
            }

            // Verificar se o artista existe
            bool artistaExiste = await _context.Artista
                .AnyAsync(a => a.IdArtista == album.IdArtista);

            if (!artistaExiste)
            {
                ModelState.AddModelError(
                    nameof(album.IdArtista),
                    "Selecione um artista válido.");
            }

            // Verificar se a categoria existe
            bool categoriaExiste = await _context.Categoria
                .AnyAsync(c => c.IdCategoria == album.IdCategoria);

            if (!categoriaExiste)
            {
                ModelState.AddModelError(
                    nameof(album.IdCategoria),
                    "Selecione uma categoria válida.");
            }

            // Verificar se o artista já tem um álbum com esse nome
            if (artistaExiste && !string.IsNullOrWhiteSpace(album.NomeAlbum))
            {
                bool albumDuplicado = await _context.Album.AnyAsync(a =>
                    a.IdArtista == album.IdArtista &&
                    a.NomeAlbum == album.NomeAlbum.Trim());

                if (albumDuplicado)
                {
                    ModelState.AddModelError(
                        nameof(album.NomeAlbum),
                        "Este artista já possui um álbum com esse nome.");
                }
            }

            // Verificar se existem erros
            if (!ModelState.IsValid)
            {
                await CarregarListasAsync(album.IdArtista, album.IdCategoria);

                return View(album);
            }

            // Salvar álbum no banco
            album.NomeAlbum = album.NomeAlbum.Trim();

            _context.Album.Add(album);
            await FotoUpload.SalvarCadastroAsync(
                _context, foto, _environment, "Albuns", caminho => album.CaminhoFoto = caminho);

            TempData["Mensagem"] = "Álbum cadastrado com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }

        // EXIBIR ÁLBUNS PARA EXCLUSÃO

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Excluir()
        {
            var albuns = await _context.Album
                .AsNoTracking()
                .Include(a => a.IdArtistaNavigation)
                .Include(a => a.IdCategoriaNavigation)
                .Include(a => a.Musica)
                .OrderBy(a => a.NomeAlbum)
                .ToListAsync();

            return View(albuns);
        }

        // EXCLUIR ÁLBUM

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var album = await _context.Album
                .Include(a => a.Musica)
                .Include(a => a.IdOuvinte)
                .FirstOrDefaultAsync(a => a.IdAlbum == id);

            if (album == null)
            {
                return NotFound();
            }

            // As músicas continuam cadastradas, apenas ficam sem álbum
            foreach (var musica in album.Musica)
            {
                musica.IdAlbum = null;
            }

            // Remover vínculos com favoritos
            album.IdOuvinte.Clear();

            _context.Album.Remove(album);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = "Álbum excluído com sucesso!";
            }
            catch (DbUpdateException)
            {
                TempData["Erro"] = "Não foi possível excluir este álbum.";
            }

            return RedirectToAction(nameof(Excluir));
        }

        // CARREGAR ARTISTAS E CATEGORIAS NOS SELECTS

        private async Task CarregarListasAsync(
            int? artistaSelecionado = null,
            int? categoriaSelecionada = null)
        {
            var artistas = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();

            ViewBag.Artistas = new SelectList(
                artistas,
                "IdArtista",
                "Nome",
                artistaSelecionado);

            var categorias = await _context.Categoria
                .AsNoTracking()
                .OrderBy(c => c.Nome)
                .ToListAsync();

            ViewBag.Categorias = new SelectList(
                categorias,
                "IdCategoria",
                "Nome",
                categoriaSelecionada);
        }
    }
}
