using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using music_hub.Data;
using music_hub.ViewModels;

namespace music_hub.Controllers
{
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly MusicHubContext _context;

        public PerfilController(MusicHubContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Recupera o ID do usuário conectado
            var idUsuario = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idUsuario, out int id))
            {
                return Unauthorized();
            }

            // Consulta o usuário
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
            {
                return NotFound();
            }

            var perfil = new PerfilViewModel
            {
                Usuario = usuario
            };

            // Se for ouvinte, carrega as playlists disponíveis
            if (usuario.TipoUsuario == "Ouvinte")
            {
                perfil.Playlists = await _context.Playlist
                    .Where(p => !p.ExcluirPlaylist)
                    .OrderBy(p => p.Nome)
                    .ToListAsync();
            }

            return View(perfil);
        }

        public async Task<IActionResult> Playlists()
        {
            // Recupera o ID do usuário conectado
            var idUsuario = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idUsuario, out int id))
            {
                return Unauthorized();
            }

            // Procura o usuário
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
            {
                return NotFound();
            }

            if (usuario.TipoUsuario != "Ouvinte")
            {
                return Forbid();
            }

            var playlists = await _context.Playlist
                .Where(p => !p.ExcluirPlaylist)
                .OrderBy(p => p.Nome)
                .ToListAsync();

            // Envia as playlists para a View
            return View(playlists);
        }

        // EXIBIR DADOS PARA EDIÇÃO DO PERFIL
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
            {
                return Unauthorized();
            }

            var usuario = await _context.Usuario
                .Include(u => u.Ouvinte)
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
            {
                return NotFound();
            }

            var model = new EditarUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email,
                CaminhoFoto = usuario.CaminhoFoto,
                Celular = usuario.Ouvinte?.Celular
            };

            return View(model);
        }
    }
}
}