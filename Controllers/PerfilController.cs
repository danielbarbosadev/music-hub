using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using music_hub.Data;
using music_hub.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using music_hub.Models;

namespace music_hub.Controllers
{
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly MusicHubContext _context;
        private readonly IWebHostEnvironment _environment;

        public PerfilController(MusicHubContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(int? id)
        {
            // ID de quem está conectado
            var idUsuarioLogado = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idUsuarioLogado, out int idLogado))
                return Unauthorized();

            int idPerfil = id ?? idLogado;

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == idPerfil &&
                    !u.Excluido
                );

            if (usuario == null)
                return NotFound();

            var perfil = new PerfilViewModel
            {
                Usuario = usuario,

                MeuPerfil = idPerfil == idLogado
            };

            if (usuario.TipoUsuario == "Ouvinte")
            {
                perfil.Playlists = await _context.Playlist
                    .Where(p =>
                        p.IdOuvinte == idPerfil &&
                        !p.ExcluirPlaylist
                    )
                    .OrderBy(p => p.Nome)
                    .ToListAsync();
            }

            return View(perfil);
        }

        public async Task<IActionResult> Playlists()
        {
            // Recupera o ID do usuário conectado
            var idUsuario = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idUsuario, out int id))
            {
                return Unauthorized();
            }

            // Procura o usuário
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
            {
                return NotFound();
            }

            if (usuario.TipoUsuario != "Ouvinte")
            {
                return Forbid();
            }

            var playlists = await _context.Playlist
                .Where(p => p.IdOuvinte == id && !p.ExcluirPlaylist)
                .OrderBy(p => p.Nome)
                .ToListAsync();

            // Envia as playlists para a View
            return View(playlists);
        }



        // EXIBIR DADOS PARA EDIÇÃO DO PERFIL
        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
                return Unauthorized();

            var usuario = await _context.Usuario
                .Include(u => u.Ouvinte)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
                return NotFound();

            var model = new EditarUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email,
                CaminhoFotoAtual = usuario.CaminhoFoto,
                Celular = usuario.Ouvinte.FirstOrDefault()?.Celular
            };

            return View(model);
        }


        // SALVAR ALTERAÇÕES DO PERFIL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
                return Unauthorized();

            if (model.IdUsuario != id)
                return Forbid();

            var usuario = await _context.Usuario
                .Include(u => u.Ouvinte)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
                return NotFound();

            // Mantém a foto atual caso haja erro no formulário.
            model.CaminhoFotoAtual = usuario.CaminhoFoto;

            if (!ModelState.IsValid)
                return View(model);

            model.Nome = model.Nome.Trim();
            model.Email = model.Email.Trim();

            // Verifica se o nome já pertence a outro usuário.
            bool nomeExiste = await _context.Usuario.AnyAsync(u =>
                u.IdUsuario != id &&
                !u.Excluido &&
                u.Nome == model.Nome
            );

            if (nomeExiste)
            {
                ModelState.AddModelError(
                    nameof(model.Nome),
                    "Este nome já está sendo utilizado."
                );
            }

            // Verifica se o e-mail já pertence a outro usuário.
            bool emailExiste = await _context.Usuario.AnyAsync(u =>
                u.IdUsuario != id &&
                !u.Excluido &&
                u.Email == model.Email
            );

            if (emailExiste)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Este e-mail já está sendo utilizado."
                );
            }

            if (!ModelState.IsValid)
                return View(model);

            string? fotoAntiga = usuario.CaminhoFoto;

            // Atualiza a foto somente quando um novo arquivo for enviado.
            if (model.Foto != null && model.Foto.Length > 0)
            {
                var erroFoto = FotoUpload.Validar(model.Foto);
                if (erroFoto != null)
                {
                    ModelState.AddModelError(nameof(model.Foto), erroFoto);
                    return View(model);
                }

                usuario.CaminhoFoto = await FotoUpload.SalvarAsync(model.Foto, _environment, "Usuarios");
            }

            // Atualiza os dados do usuário.
            usuario.Nome = model.Nome;
            usuario.Email = model.Email;

            var ouvinte = usuario.Ouvinte.FirstOrDefault();

            if (ouvinte != null)
            {
                ouvinte.Celular = string.IsNullOrWhiteSpace(model.Celular)
                    ? null
                    : model.Celular.Trim();
            }

            await _context.SaveChangesAsync();

            if (model.Foto != null && model.Foto.Length > 0 && !string.IsNullOrEmpty(fotoAntiga) && fotoAntiga.StartsWith("/imgs/Usuarios/", StringComparison.OrdinalIgnoreCase))
            {
                string caminhoAntigo = Path.Combine(
                    _environment.WebRootPath,
                    fotoAntiga.TrimStart('/')
                        .Replace('/', Path.DirectorySeparatorChar)
                );

                if (System.IO.File.Exists(caminhoAntigo))
                {
                    System.IO.File.Delete(caminhoAntigo);
                }
            }

            // Atualiza o nome e a foto armazenados no cookie.
            var claims = User.Claims
                .Where(c =>
                    c.Type != ClaimTypes.Name &&
                    c.Type != "CaminhoFoto"
                )
                .ToList();

            // Atualiza o nome.
            claims.Add(new Claim(ClaimTypes.Name, usuario.Nome));

            // Atualiza a foto, caso exista.
            if (!string.IsNullOrWhiteSpace(usuario.CaminhoFoto))
            {
                claims.Add(new Claim("CaminhoFoto", usuario.CaminhoFoto));
            }

            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidade)
            );

            TempData["Mensagem"] = "Perfil atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
                return Unauthorized();

            var usuario = await _context.Usuario
                .Include(u => u.Ouvinte)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
                return NotFound();

            var model = new EditarUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email,
                CaminhoFotoAtual = usuario.CaminhoFoto,
                Celular = usuario.Ouvinte.FirstOrDefault()?.Celular
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Admin(EditarUsuarioViewModel model)
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
                return Unauthorized();

            if (model.IdUsuario != id)
                return Forbid();

            var usuario = await _context.Usuario
                .Include(u => u.Ouvinte)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    !u.Excluido
                );

            if (usuario == null)
                return NotFound();

            // Mantém a foto atual caso haja erro no formulário.
            model.CaminhoFotoAtual = usuario.CaminhoFoto;

            if (!ModelState.IsValid)
                return View(model);

            model.Nome = model.Nome.Trim();
            model.Email = model.Email.Trim();

            // Verifica se o nome já pertence a outro usuário.
            bool nomeExiste = await _context.Usuario.AnyAsync(u =>
                u.IdUsuario != id &&
                !u.Excluido &&
                u.Nome == model.Nome
            );

            if (nomeExiste)
            {
                ModelState.AddModelError(
                    nameof(model.Nome),
                    "Este nome já está sendo utilizado."
                );
            }

            // Verifica se o e-mail já pertence a outro usuário.
            bool emailExiste = await _context.Usuario.AnyAsync(u =>
                u.IdUsuario != id &&
                !u.Excluido &&
                u.Email == model.Email
            );

            if (emailExiste)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Este e-mail já está sendo utilizado."
                );
            }

            if (!ModelState.IsValid)
                return View(model);

            string? fotoAntiga = usuario.CaminhoFoto;

            // Atualiza a foto somente quando um novo arquivo for enviado.
            if (model.Foto != null && model.Foto.Length > 0)
            {
                var erroFoto = FotoUpload.Validar(model.Foto);
                if (erroFoto != null)
                {
                    ModelState.AddModelError(nameof(model.Foto), erroFoto);
                    return View(model);
                }

                usuario.CaminhoFoto = await FotoUpload.SalvarAsync(model.Foto, _environment, "Usuarios");
            }

            // Atualiza os dados do usuário.
            usuario.Nome = model.Nome;
            usuario.Email = model.Email;

            var ouvinte = usuario.Ouvinte.FirstOrDefault();

            if (ouvinte != null)
            {
                ouvinte.Celular = string.IsNullOrWhiteSpace(model.Celular)
                    ? null
                    : model.Celular.Trim();
            }

            await _context.SaveChangesAsync();

            if (model.Foto != null && model.Foto.Length > 0 && !string.IsNullOrEmpty(fotoAntiga) && fotoAntiga.StartsWith("/imgs/Usuarios/", StringComparison.OrdinalIgnoreCase))
            {
                string caminhoAntigo = Path.Combine(
                    _environment.WebRootPath,
                    fotoAntiga.TrimStart('/')
                        .Replace('/', Path.DirectorySeparatorChar)
                );

                if (System.IO.File.Exists(caminhoAntigo))
                {
                    System.IO.File.Delete(caminhoAntigo);
                }
            }

            // Atualiza o nome armazenado no cookie.
            var claims = User.Claims
                .Where(c => c.Type != ClaimTypes.Name)
                .ToList();

            claims.Add(new Claim(ClaimTypes.Name, usuario.Nome));

            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidade)
            );

            TempData["Mensagem"] = "Perfil atualizado com sucesso!";

            return RedirectToAction(nameof(Admin));
        }



        [HttpGet]
        public async Task<IActionResult> CriarPlaylist()
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
                return Unauthorized();

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id && !u.Excluido);

            if (usuario == null)
                return NotFound();

            if (usuario.TipoUsuario != "Ouvinte")
                return Forbid();

            var ouvinte = await _context.Ouvinte
                .FirstOrDefaultAsync(o => o.IdOuvinte == id);

            if (ouvinte == null)
                return NotFound("Ouvinte não encontrado.");

            return View("~/Views/Playlists/CriarPlaylist.cshtml",
                new CriarPlaylistViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarPlaylist(CriarPlaylistViewModel model)
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuario, out int id))
                return Unauthorized();

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id && !u.Excluido);

            if (usuario == null)
                return NotFound();

            if (usuario.TipoUsuario != "Ouvinte")
                return Forbid();

            var ouvinte = await _context.Ouvinte
                .FirstOrDefaultAsync(o => o.IdOuvinte == id);

            if (ouvinte == null)
                return NotFound("Ouvinte não encontrado.");

            model.Nome = model.Nome?.Trim();
            model.Descricao = model.Descricao?.Trim();

            if (!ModelState.IsValid)
                return View("~/Views/Playlists/CriarPlaylist.cshtml", model);

            if (string.IsNullOrWhiteSpace(model.Nome))
            {
                var quantidade = await _context.Playlist
                    .CountAsync(p =>
                        p.IdOuvinte == ouvinte.IdOuvinte &&
                        !p.ExcluirPlaylist);

                model.Nome = $"Playlist {quantidade + 1}";
            }

            string? caminhoFoto = null;

            if (model.Foto != null && model.Foto.Length > 0)
            {
                var erroFoto = FotoUpload.Validar(model.Foto);

                if (erroFoto != null)
                {
                    ModelState.AddModelError(nameof(model.Foto), erroFoto);

                    return View("~/Views/Playlists/CriarPlaylist.cshtml", model);
                }

                caminhoFoto = await FotoUpload.SalvarAsync(
                    model.Foto,
                    _environment,
                    "Playlists"
                );
            }

            var playlist = new Playlist
            {
                IdOuvinte = ouvinte.IdOuvinte,
                Nome = model.Nome,
                Descricao = model.Descricao,
                CaminhoFoto = caminhoFoto,
                ExcluirPlaylist = false
            };

            _context.Playlist.Add(playlist);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Playlist criada com sucesso!";

            return RedirectToAction(nameof(Index));
        }
    }
}