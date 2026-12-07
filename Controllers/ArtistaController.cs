
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using music_hub.Data;
using music_hub.Models;

namespace music_hub.Controllers
{
    public class ArtistaController : Controller
    {
        private readonly MusicHubContext _context;

        public ArtistaController(MusicHubContext context)
        {
            _context = context;
        }

        // EXIBIR PÁGINA INICIAL
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // EXIBIR FORMULÁRIO DE CADASTRO
        //[Authorize(Roles = "Administrador")]
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        // CADASTRAR ARTISTA
        //[Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(Artista artista)
        {
            // Validar nome do artista
            if (string.IsNullOrWhiteSpace(artista.Nome))
            {
                ModelState.AddModelError(
                    nameof(artista.Nome),
                    "Informe o nome do artista.");
            }

            // Verificar se existem erros
            if (!ModelState.IsValid)
            {
                return View(artista);
            }

            // Salvar artista no banco
            _context.Artista.Add(artista);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Artista cadastrado com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }

        // EXIBIR ARTISTAS CADASTRADOS
        //[Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Excluir()
        {
            var artistas = await _context.Artista
                .OrderBy(a => a.Nome)
                .ToListAsync();

            return View(artistas);
        }

        // EXCLUIR ARTISTA
        //[Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var artista = await _context.Artista
                .FirstOrDefaultAsync(a => a.IdArtista == id);

            if (artista == null)
            {
                return NotFound();
            }

            _context.Artista.Remove(artista);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensagem"] =
                    "Artista excluído com sucesso!";
            }
            catch (DbUpdateException)
            {
                TempData["Erro"] =
                    "Não foi possível excluir este artista, pois existem músicas ou álbuns vinculados.";
            }

            return RedirectToAction(nameof(Excluir));
        }
    }
}
