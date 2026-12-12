using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        [HttpGet]
        public async Task<IActionResult> Detalhes(int id)
        {
            // Identifica o usuário logado.
            int? idOuvinte = int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var id2
            ) ? id2 : null;


            // Busca a playlist e verifica se o proprietário está ativo.
            var playlistInfo = await _context.Playlist
                .Where(p =>
                    p.IdPlaylist == id &&
                    !p.ExcluirPlaylist &&
                    !p.IdOuvinteNavigation.Usuario.Excluido
                )
                .Select(p => new
                {
                    p.IdPlaylist,
                    p.IdOuvinte,
                    p.Nome,
                    p.CaminhoFoto,
                    NomeUsuario = p.IdOuvinteNavigation.Usuario.Nome
                })
                .FirstOrDefaultAsync();

            if (playlistInfo == null)
                return NotFound();


            // Busca as músicas da playlist.
            List<FaixaViewModel> faixas = await (
                from mp in _context.MusicaPlaylist
                join musica in _context.Musica
                    on mp.IdMusica equals musica.IdMusica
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


            // Busca as playlists do usuário logado.
            var playlists = await _context.Playlist
                .Where(p =>
                    p.IdOuvinte == idOuvinte &&
                    !p.ExcluirPlaylist &&
                    !p.IdOuvinteNavigation.Usuario.Excluido
                )
                .OrderBy(p => p.Nome)
                .Select(p => new PlaylistOpcaoViewModel
                {
                    IdPlaylist = p.IdPlaylist,
                    Nome = p.Nome
                })
                .ToListAsync();


            // Monta o ViewModel.
            return View(new PlaylistDetalhesViewModel
            {
                IdPlaylist = playlistInfo.IdPlaylist,
                IdOuvinte = playlistInfo.IdOuvinte,
                NomePlaylist = playlistInfo.Nome,
                NomeUsuario = playlistInfo.NomeUsuario,
                CaminhoFoto = playlistInfo.CaminhoFoto,

                MinhaPlaylist = idOuvinte.HasValue &&
                                playlistInfo.IdOuvinte == idOuvinte.Value,

                Faixas = faixas,
                Playlists = playlists
            });
        }


        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarMusica(
            int idPlaylist,
            int idMusica)
        {
            var valorId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(valorId, out var idOuvinte))
                return Unauthorized(new
                {
                    mensagem = "Faça login para adicionar músicas."
                });

            bool playlistEhDoUsuario = await _context.Playlist
                .AnyAsync(p =>
                    p.IdPlaylist == idPlaylist &&
                    p.IdOuvinte == idOuvinte &&
                    !p.ExcluirPlaylist
                );

            if (!playlistEhDoUsuario)
                return NotFound(new
                {
                    mensagem = "Playlist não encontrada."
                });

            if (!await _context.Musica.AnyAsync(
                m => m.IdMusica == idMusica))
                return NotFound(new
                {
                    mensagem = "Música não encontrada."
                });

            bool jaExiste = await _context.MusicaPlaylist
                .AnyAsync(mp =>
                    mp.IdPlaylist == idPlaylist &&
                    mp.IdMusica == idMusica
                );

            if (jaExiste)
                return Conflict(new
                {
                    mensagem = "Essa música já está na playlist."
                });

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

            return Json(new
            {
                mensagem = "Música adicionada à playlist!"
            });
        }

        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirPlaylist(int id)
        {
            var valorId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(valorId, out var idOuvinte))
                return Unauthorized();

            var playlist = await _context.Playlist
                .FirstOrDefaultAsync(p =>
                    p.IdPlaylist == id &&
                    p.IdOuvinte == idOuvinte &&
                    !p.ExcluirPlaylist
                );

            if (playlist is null)
                return NotFound();

            var musicasPlaylist = await _context.MusicaPlaylist
                .Where(mp => mp.IdPlaylist == id)
                .ToListAsync();

            _context.MusicaPlaylist.RemoveRange(musicasPlaylist);

            _context.Playlist.Remove(playlist);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Playlist excluída com sucesso!";

            return RedirectToAction("Index", "Perfil");
        }
    }
}