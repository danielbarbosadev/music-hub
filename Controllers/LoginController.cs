using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using music_hub.Data;
using music_hub.Models;
using music_hub.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace music_hub.Controllers
{
    public class LoginController : Controller
    {
        private readonly MusicHubContext _contextDB;
        private readonly IPasswordHasher<Usuario> _senhaHaser;


        public LoginController(MusicHubContext contextDB, IPasswordHasher<Usuario> senhaHaser)
        {
            _contextDB = contextDB;
            _senhaHaser = senhaHaser;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            Usuario? usuario = await _contextDB.Usuario
                        .FirstOrDefaultAsync(u => u.Email == loginModel.Email);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos.");
                return View(loginModel);
            }

            var resultadoSenha = _senhaHaser.VerifyHashedPassword(usuario, usuario.SenhaHash, loginModel.Senha);

            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos.");
                return View(loginModel);
            }

            if (resultadoSenha == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.SenhaHash = _senhaHaser.HashPassword(usuario, loginModel.Senha);
                await _contextDB.SaveChangesAsync();
            }

            bool administrador = await _contextDB.Admin.AnyAsync(a => a.IdAdministrador == usuario.IdUsuario);

            bool ouvinte = await _contextDB.Ouvinte.AnyAsync(o => o.IdOuvinte == usuario.IdUsuario);

            string? tipoUsuario = administrador? "admin" : ouvinte ? "ouvinte" : null;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome)
            };

            var esquema = CookieAuthenticationDefaults.AuthenticationScheme;
            var identidade = new ClaimsIdentity(claims, esquema);

            await HttpContext.SignInAsync(esquema, new ClaimsPrincipal(identidade));

            return RedirectToAction("Index", "Home");
        }
    }
}