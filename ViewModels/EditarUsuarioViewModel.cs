
using System.ComponentModel.DataAnnotations;

namespace music_hub.ViewModels
{
    public class EditarUsuarioViewModel
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Informe seu nome.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Arquivo selecionado pelo usuário.
        public IFormFile? Foto { get; set; }

        // Caminho da foto que já está salva no perfil.
        public string? CaminhoFotoAtual { get; set; }

        [StringLength(20)]
        public string? Celular { get; set; }
    }
}
