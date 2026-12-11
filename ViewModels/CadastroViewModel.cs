using System;
using System.ComponentModel.DataAnnotations;

namespace music_hub.ViewModels;

public class CadastroViewModel
{   
    [Required(ErrorMessage = "Informe seu e-mail")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    public string? Email { get; set; }


    [Required(ErrorMessage = "Informe sua senha")]
    [MinLength(8, ErrorMessage = "Sua senha deve ter pelo menos 8 caracteres")]
    public string? Senha {get; set;}

    [Required(ErrorMessage = "Informe nome de usuário")]
    [MinLength(2, ErrorMessage = "Seu nome deve ter pelo menos 2 caracteres")]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "Informe sua idade")]
    [Range(13, 120, ErrorMessage = "A idade deve estar entre 13 e 120 anos.")]
    public int? Idade { get; set; }

    [Required(ErrorMessage = "Informe seu gênero")]
    public string? Genero { get; set; }
}
