using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using music_hub.Data;
using music_hub.Models;
using music_hub.ViewModels;

namespace music_hub.Controllers
{
    public class CadastroController : Controller
    {
        private readonly MusicHubContext _contextDB;
        private readonly IPasswordHasher<Usuario> _senhaHasher;

        public CadastroController(MusicHubContext contextDB, IPasswordHasher<Usuario> senhaHasher)
        {
            _contextDB = contextDB;
            _senhaHasher = senhaHasher;
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View(new CadastroViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(CadastroViewModel cadastroModel)
        {
            if (!ModelState.IsValid)
            {
                return View(cadastroModel);
            }
            
            bool emailExiste = await _contextDB.Usuario.AnyAsync(u => u.Email == cadastroModel.Email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Esse e-mail já está cadastrado");
            }

            bool nomeUsuarioExiste = await _contextDB.Usuario.AnyAsync(u => u.Nome == cadastroModel.Nome);

            if (nomeUsuarioExiste)
            {
                ModelState.AddModelError("Nome", "Já existe usuário com esse nome");
            }

            if (!ModelState.IsValid)
            {
                return View(cadastroModel);
            }

            Usuario novoUsuario = new()
            {
                Nome = cadastroModel.Nome!,
                Email = cadastroModel.Email!,
                Genero = cadastroModel.Genero!,
                Idade = (short)cadastroModel.Idade!.Value,
                TipoUsuario = "Ouvinte"
            };

            novoUsuario.SenhaHash = _senhaHasher.HashPassword(novoUsuario, cadastroModel.Senha!);
            
            novoUsuario.Ouvinte.Add(new Ouvinte());
            _contextDB.Usuario.Add(novoUsuario);

            await _contextDB.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário cadastrado com sucesso";

            return RedirectToAction("Index", "Login");
        }       
    }
}