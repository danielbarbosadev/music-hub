
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace music_hub.ViewModels;

public class CriarPlaylistViewModel
{
    [StringLength(20, ErrorMessage = "O nome deve ter no máximo 20 caracteres.")]
    public string? Nome { get; set; }

    [StringLength(255, ErrorMessage = "A descrição deve ter no máximo 255 caracteres.")]
    public string? Descricao { get; set; }

    public IFormFile? Foto { get; set; }
}
