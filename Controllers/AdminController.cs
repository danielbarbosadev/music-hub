using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using music_hub.Data;
using music_hub.Models;
using music_hub.ViewModels;

namespace music_hub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly MusicHubContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IWebHostEnvironment _environment;


        public AdminController(MusicHubContext context, IPasswordHasher<Usuario> passwordHasher, IWebHostEnvironment environment)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _environment = environment;

        }

        public ActionResult CadastrarAdmin()
        {
            return View(new CadastrarAdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CadastrarAdmin(CadastrarAdminViewModel model)
        {
            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }

            if (string.IsNullOrWhiteSpace(model.Nif))
            {
                ModelState.AddModelError("NIF", "Informe o NIF.");
            }
            else
            {
                bool nifExiste = await _context.Admin.AnyAsync(a => a.Nif == model.Nif);

                if (nifExiste)
                {
                    ModelState.AddModelError("NIF", "Este NIF já está cadastrado.");
                }
            }

            var erroFoto = FotoUpload.Validar(model.Foto);
            if (erroFoto != null)
            {
                ModelState.AddModelError(nameof(model.Foto), erroFoto);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Usuario usuario = new()
            {
                Nome = model.Nome,
                Email = model.Email,
                DataCadastro = DateTime.Now,
                Genero = model.Genero,
                Idade = (short)model.Idade,
                TipoUsuario = "Admin",
                Excluido = false
            };


            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, model.Senha);

            usuario.Admin.Add(new Admin
            {
                Nif = model.Nif,
                TipoUsuario = "Admin"
            });

            _context.Usuario.Add(usuario);
            await FotoUpload.SalvarCadastroAsync(
                _context, model.Foto, _environment, "Usuarios", caminho => usuario.CaminhoFoto = caminho);

            TempData["Sucesso"] = "Administrador cadastrado com sucesso";

            return RedirectToAction(nameof(CadastrarAdmin));
        }
        // LISTAR USUÁRIOS ATIVOS E INATIVOS
        [HttpGet]
        public async Task<IActionResult> GerenciarUsuarios()
        {
            var usuarios = await _context.Usuario
                .AsNoTracking()
                .OrderBy(u => u.Excluido)
                .ThenBy(u => u.TipoUsuario)
                .ThenBy(u => u.Nome)
                .Select(u => new UsuarioGerenciarViewModel
                {
                    IdUsuario = u.IdUsuario,
                    Nome = u.Nome,
                    Email = u.Email,
                    DataCadastro = u.DataCadastro,
                    CaminhoFoto = u.CaminhoFoto,
                    TipoUsuario = u.TipoUsuario,
                    Excluido = u.Excluido
                })
                .ToListAsync();

            return View(usuarios);
        }


        // DESATIVAR USUÁRIO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesativarUsuario(int id)
        {
            var idLogadoTexto = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idLogadoTexto, out int idAdministrador))
                return Unauthorized();

            // Impede que o administrador desative a própria conta.
            if (id == idAdministrador)
            {
                TempData["Erro"] = "Você não pode desativar a própria conta.";
                return RedirectToAction(nameof(GerenciarUsuarios));
            }

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            if (usuario.Excluido)
            {
                TempData["Erro"] = "Este usuário já está inativo.";
                return RedirectToAction(nameof(GerenciarUsuarios));
            }

            // Impede a desativação do último administrador ativo.
            if (usuario.TipoUsuario == "Admin")
            {
                int administradoresAtivos = await _context.Usuario
                    .CountAsync(u => u.TipoUsuario == "Admin" && !u.Excluido);

                if (administradoresAtivos <= 1)
                {
                    TempData["Erro"] = "Não é possível desativar o último administrador ativo.";
                    return RedirectToAction(nameof(GerenciarUsuarios));
                }
            }

            // Exclusão lógica: não remove o registro do banco.
            usuario.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Mensagem"] =
                $"O usuário {usuario.Nome} foi desativado. Os dados foram mantidos.";

            return RedirectToAction(nameof(GerenciarUsuarios));
        }


        // REATIVAR USUÁRIO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtivarUsuario(int id)
        {
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            if (!usuario.Excluido)
            {
                TempData["Erro"] = "Este usuário já está ativo.";
                return RedirectToAction(nameof(GerenciarUsuarios));
            }

            usuario.Excluido = false;

            await _context.SaveChangesAsync();

            TempData["Mensagem"] =
                $"O usuário {usuario.Nome} foi reativado com sucesso.";

            return RedirectToAction(nameof(GerenciarUsuarios));
        }
    }
}
