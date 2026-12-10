using System;
using System.ComponentModel.DataAnnotations;

namespace music_hub.ViewModels;

public class CadastrarAdminViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(6, ErrorMessage = "A senha deve possuir pelo menos 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o tipo de usuário.")]
    public string TipoUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe sua idade")]
    [Range(13, 120, ErrorMessage = "A idade deve estar entre 13 e 120 anos.")]
    public int? Idade { get; set; }

    [StringLength(20)]
    public string? Celular { get; set; }

    [Required(ErrorMessage = "Informe seu gênero")]
    public string? Genero { get; set; }

    [StringLength(20)]
    public string? Nif { get; set; }

    public IFormFile? CaminhoFoto { get; set;}

    
}
