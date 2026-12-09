using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using music_hub.Data;
using music_hub.Models;
using music_hub.ViewModels;

namespace music_hub.Controllers
{
    public class HomeController : Controller
    {
        private readonly MusicHubContext _context;

        public HomeController(MusicHubContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var albuns = await _context.Album.Include(a => a.IdArtistaNavigation).OrderBy(a => Guid.NewGuid()).ToListAsync();
            var musicas = await _context.Musica.Include(m => m.IdArtistaNavigation).Include(m => m.Album).OrderBy(m => Guid.NewGuid()).ToListAsync();
            var artistas = await _context.Artista.OrderBy(ar => Guid.NewGuid()).ToListAsync();

            var home = new HomeViewModel
            {
                Albuns = albuns,
                Musicas = musicas,  
                Artistas =  artistas
            };

            return View(home);
        }
    }
}
