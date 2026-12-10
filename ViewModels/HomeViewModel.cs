using music_hub.Models;

namespace music_hub.ViewModels;
public class HomeViewModel
{
    public List<Album> Albuns { get; set; } = [];
    public List<Musica> Musicas { get; set; } = [];
    public List<Artista> Artistas { get; set; } = [];
}
