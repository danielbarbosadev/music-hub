using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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

            return View(new AlbumDetalhesViewModel
            {
                NomeAlbum = album.NomeAlbum,
                NomeArtista = album.NomeArtista,
                Faixas = faixas
            });
        }


    }
}