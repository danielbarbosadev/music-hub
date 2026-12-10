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
                        .FirstOrDefaultAsync(u => u.Email == loginModel.Email && !u.Excluido);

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

            string? tipoUsuario = administrador ? "Admin" : ouvinte ? "Ouvinte" : null;

            if (tipoUsuario == null)
            {
                ModelState.AddModelError("", "Não foi possível entrar com esta conta.");
                return View(loginModel);
            }

            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Role, tipoUsuario!)
            };

            // Adiciona o caminho da foto ao cookie, caso exista.
            if (!string.IsNullOrWhiteSpace(usuario.CaminhoFoto))
            {
                claims.Add(new Claim("CaminhoFoto", usuario.CaminhoFoto));
            }

            var esquema = CookieAuthenticationDefaults.AuthenticationScheme;
            var identidade = new ClaimsIdentity(claims, esquema);
            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(esquema, principal);
            
            if (tipoUsuario == "Admin")
            {
                return RedirectToAction("Admin", "Perfil");
            }
            
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Remove os cookies de autenticação
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // redireciona o usuário para a tela de login.
            return RedirectToAction("Index", "Login");
        }
    }
}