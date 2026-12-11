using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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

            int? idOuvinte = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id2) ? id2 : null;

            var playlists = await _context.Playlist
                .Where(p => p.IdOuvinte == idOuvinte && !p.ExcluirPlaylist)
                .OrderBy(p => p.Nome)
                .Select(p => new PlaylistOpcaoViewModel
                {
                    IdPlaylist = p.IdPlaylist,
                    Nome = p.Nome
                })
                .ToListAsync();

            var playlistInfo = await _context.Playlist
                .Where(p => p.IdPlaylist == id && !p.ExcluirPlaylist)
                .Select(p => new { p.Nome, NomeUsuario = p.IdOuvinteNavigation.Usuario.Nome })
                .FirstOrDefaultAsync();

            if (playlistInfo is null)
                return NotFound();

            return View(new PlaylistDetalhesViewModel
            {
                NomePlaylist = playlistInfo.Nome,
                NomeUsuario = playlistInfo.NomeUsuario,
                Faixas = faixas,
                Playlists = playlists
            });
        }

        // Adiciona uma música no fim de uma playlist do usuário logado (INSERT em MUSICA_PLAYLIST).
        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarMusica(int idPlaylist, int idMusica)
        {
            var valorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(valorId, out var idOuvinte))
                return Unauthorized(new { mensagem = "Faça login para adicionar músicas." });

            // A playlist precisa existir, não estar excluída e ser do usuário logado
            bool playlistEhDoUsuario = await _context.Playlist.AnyAsync(p =>
                p.IdPlaylist == idPlaylist && p.IdOuvinte == idOuvinte && !p.ExcluirPlaylist);

            if (!playlistEhDoUsuario)
                return NotFound(new { mensagem = "Playlist não encontrada." });

            if (!await _context.Musica.AnyAsync(m => m.IdMusica == idMusica))
                return NotFound(new { mensagem = "Música não encontrada." });

            // A chave da tabela é (IdMusica, IdPlaylist): a mesma música não pode entrar duas vezes
            bool jaExiste = await _context.MusicaPlaylist
                .AnyAsync(mp => mp.IdPlaylist == idPlaylist && mp.IdMusica == idMusica);

            if (jaExiste)
                return Conflict(new { mensagem = "Essa música já está na playlist." });

            // Nova música vai para o fim: maior posição + 1 (ou 1 se a playlist estiver vazia)
            int ultimaPosicao = await _context.MusicaPlaylist
                .Where(mp => mp.IdPlaylist == idPlaylist)
                .MaxAsync(mp => (int?)mp.Posicao) ?? 0;

            _context.MusicaPlaylist.Add(new MusicaPlaylist
            {
                IdPlaylist = idPlaylist,
                IdMusica = idMusica,
                Posicao = ultimaPosicao + 1
            });

            await _context.SaveChangesAsync();
            return Json(new { mensagem = "Música adicionada à playlist!" });
        }


    }
}