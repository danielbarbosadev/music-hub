using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using music_hub.Data;
using music_hub.Models;

namespace music_hub.Controllers
{
    public class AlbumController : Controller
    {
        private readonly MusicHubContext _context;

        public AlbumController(MusicHubContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> Detalhes(int id)
        {
            var album = await _context.Album
                .Where(a => a.IdAlbum == id)
                .Select(a => new
                {
                    a.NomeAlbum,
                    NomeArtista = a.IdArtistaNavigation.Nome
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
                Posicao = indice + 1,
                NomeMusica = musica.NomeMusica,
                LinkSpotify = musica.CaminhoAudio
            }).ToList();

            var idOuvinte = ObterIdUsuarioLogado();
            var favoritado = idOuvinte is not null && await _context.Ouvinte
                .AnyAsync(o => o.IdOuvinte == idOuvinte && o.IdAlbum.Any(a => a.IdAlbum == id));

            return View(new AlbumDetalhesViewModel
            {
                IdAlbum = id,
                NomeAlbum = album.NomeAlbum,
                NomeArtista = album.NomeArtista,
                Favoritado = favoritado,
                Faixas = faixas
            });
        }

        // Alterna o favorito: se o álbum já está nos favoritos, remove; senão, adiciona.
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
            // return int.TryParse(valor, out var id) ? id : null;
            return 1; // Usuário teste
        }

    }
}