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

            if (model.CaminhoFoto != null)
            {
                var extensao = Path.GetExtension(model.CaminhoFoto.FileName).ToLower();

                string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Foto", "Formato de imagem inválido");
                }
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

            if (model.CaminhoFoto != null)
            {
                // Define a pasta onde as fotos serão armazenadas
                // _environment.WebRootPath: retorna o caminho físico da pasta wwwroot
                // Path.Combine(): combina as partes do caminho, utilizando os separadores adequados do sistema operacional.
                // "imgs", "usuarios" -> são as subpastas onde as imagens serão armazenadas.
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

                // Cria a pasta caso ela não exista
                Directory.CreateDirectory(pasta);

                // Obtém a extensão da imagem (que já validamos antes)
                var extensao = Path.GetExtension(model.CaminhoFoto.FileName).ToLower();

                // gera um nome único para a imagem
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;

                // Monta o caminho completo do arquivo
                var caminho = Path.Combine(pasta, nomeArquivo);

                // Salva a imagem
                // FileStream: classe utilizada para realizar operações de leitura e escrita em arquivos
                // FileMode.Create: cria um novo arquivo ou sobrescreve um arquivo existente
                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    // CopyToAsync(stream): copia o conteúdo da foto (que o usuário enviou: model.Foto) enviada para o arquivo
                    await model.CaminhoFoto.CopyToAsync(stream);
                }

                // Define o caminho da foto no banco de dados
                usuario.CaminhoFoto = "/imgs/usuarios/" + nomeArquivo;
            }
            
            _context.Usuario.Add(usuario);

            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Administrador cadastrado com sucesso";

            return RedirectToAction(nameof(CadastrarAdmin));
        }
    }
}
