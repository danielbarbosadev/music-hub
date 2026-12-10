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
    }
}
