using music_hub.Models;

namespace music_hub.ViewModels;

public class ExplorarViewModel
{
    public List<Musica> Musicas { get; set; } = [];
    public List<Album> Albuns { get; set; } = [];
    public List<UsuarioExplorarViewModel> Usuario { get; set; } = [];
    public List<Artista> Artistas { get; set; } = [];
}

public class UsuarioExplorarViewModel
{
    public string Nome { get; set; } = string.Empty;
    public string? CaminhoFoto { get; set; }

    public int IdUsuario { get; set; }
}