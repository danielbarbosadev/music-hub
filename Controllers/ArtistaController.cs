using Microsoft.AspNetCore.Authorization;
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
        [Authorize(Roles = "Ouvinte, Admin")]
        [HttpGet("/Artista/{id:int}")]
        public async Task<IActionResult> Index(int id)
        {
            var artista = await _context.Artista
                .Include(a => a.Musica)
                .Include(a => a.Album)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.IdArtista == id);

            if (artista == null)
            {
                return NotFound();
            }

            return View(artista);
        }

        // EXIBIR FORMULÁRIO DE CADASTRO
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        // CADASTRAR ARTISTA
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(Artista artista)
        {
            // Remover validação das propriedades de navegação
            ModelState.Remove(nameof(Artista.Album));
            ModelState.Remove(nameof(Artista.Musica));
            ModelState.Remove(nameof(Artista.Seguidor));

            // Validar nome
            if (string.IsNullOrWhiteSpace(artista.Nome))
            {
                ModelState.AddModelError(
                    nameof(artista.Nome),
                    "Informe o nome do artista.");
            }
            else
            {
                artista.Nome = artista.Nome.Trim();

                if (artista.Nome.Length > 100)
                {
                    ModelState.AddModelError(
                        nameof(artista.Nome),
                        "O nome deve ter no máximo 100 caracteres.");
                }
            }

            // Validar caminho da foto
            if (!string.IsNullOrWhiteSpace(artista.CaminhoFoto))
            {
                artista.CaminhoFoto = artista.CaminhoFoto.Trim();

                if (artista.CaminhoFoto.Length > 255)
                {
                    ModelState.AddModelError(
                        nameof(artista.CaminhoFoto),
                        "O caminho da foto deve ter no máximo 255 caracteres.");
                }
            }
            else
            {
                artista.CaminhoFoto = null;
            }

            // Verificar nome duplicado
            if (!string.IsNullOrWhiteSpace(artista.Nome))
            {
                bool nomeJaCadastrado = await _context.Artista
                    .AnyAsync(a => a.Nome == artista.Nome);

                if (nomeJaCadastrado)
                {
                    ModelState.AddModelError(
                        nameof(artista.Nome),
                        "Já existe um artista cadastrado com esse nome.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(artista);
            }

            _context.Artista.Add(artista);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Artista cadastrado com sucesso!";

            return RedirectToAction(nameof(Excluir));
        }

        // EXIBIR ARTISTAS CADASTRADOS
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Excluir()
        {
            var artistas = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();

            return View(artistas);
        }

        // EXCLUIR ARTISTA
        [Authorize(Roles = "Admin")]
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

                TempData["Mensagem"] = "Artista excluído com sucesso!";
            }
            catch (DbUpdateException)
            {
                TempData["Erro"] = "Não foi possível excluir este artista, pois existem músicas ou álbuns vinculados.";
            }

            return RedirectToAction(nameof(Excluir));
        }
    }
}
