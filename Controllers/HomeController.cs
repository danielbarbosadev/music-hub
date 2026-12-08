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
            var albuns = await _context.Album.Include(a => a.IdArtistaNavigation).OrderBy(a => a.NomeAlbum).ToListAsync();
            var musicas = await _context.Musica.Include(m => m.IdArtistaNavigation).Include(m => m.Album).ToListAsync();

            var home = new HomeViewModel
            {
                Albuns = albuns,
                Musicas = musicas  
            };

            return View(home);
        }
    }
}
