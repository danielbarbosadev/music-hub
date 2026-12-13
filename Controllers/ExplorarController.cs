using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using music_hub.Data;
using music_hub.ViewModels;

namespace music_hub.Controllers
{
    public class ExplorarController : Controller
    {
        private readonly MusicHubContext _context;

        public ExplorarController(MusicHubContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var model = new ExplorarViewModel
            {
                Musicas = await _context.Musica.AsNoTracking().OrderBy(static m => m.NomeMusica).ToListAsync(),

                Albuns = await _context.Album.AsNoTracking().OrderBy(static a => a.NomeAlbum).ToListAsync(),

                Artistas = await _context.Artista.AsNoTracking().OrderBy(a => a.Nome).ToListAsync(),

                Usuario = await _context.Usuario
                    .Where(u => !u.Excluido && u.TipoUsuario == "Ouvinte")
                    .OrderBy(u => u.Nome)
                    .Select(u => new UsuarioExplorarViewModel { Nome = u.Nome, CaminhoFoto = u.CaminhoFoto, IdUsuario = u.IdUsuario })
                    .ToListAsync()

            };

            return View(model);
        }
    }
}
