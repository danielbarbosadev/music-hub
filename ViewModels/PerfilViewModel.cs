using music_hub.Models;

namespace music_hub.ViewModels
{
    public class PerfilViewModel
    {
        public Usuario Usuario { get; set; } = null!;

        public List<Playlist> Playlists { get; set; } = new();

        public bool MeuPerfil { get; set; }

        public bool EstaSeguindo { get; set; }
    }
}
