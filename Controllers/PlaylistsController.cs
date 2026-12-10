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
    public class PlaylistsController : Controller
    {
        private readonly MusicHubContext _context;

        public PlaylistsController(MusicHubContext context)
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


            List<FaixaViewModel> faixas = await (
                from mp in _context.MusicaPlaylist
                join musica in _context.Musica on mp.IdMusica equals musica.IdMusica
                where mp.IdPlaylist == id
                orderby mp.Posicao
                select new FaixaViewModel
                {
                    IdMusica = musica.IdMusica,
                    Posicao = mp.Posicao,
                    NomeMusica = musica.NomeMusica,
                    LinkSpotify = musica.CaminhoAudio
                }
            ).ToListAsync();

            var nomePlaylist = await _context.Playlist
                .Where(p => p.IdPlaylist == id && !p.ExcluirPlaylist)
                .Select(p => p.Nome)
                .FirstOrDefaultAsync();

            if (nomePlaylist is null)
                return NotFound();
            
            return View(new PlaylistDetalhesViewModel
            {
                NomePlaylist = nomePlaylist,
                Faixas = faixas
            });
        }


    }
}