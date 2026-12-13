public class AlbumDetalhesViewModel
{
    public int IdAlbum { get; set; }
    public string NomeAlbum { get; set; } = string.Empty;
    public string NomeArtista { get; set; } = string.Empty;
    public string NomeCategoria { get; set; } = string.Empty;
    public bool Favoritado { get; set; }
    public List<FaixaViewModel> Faixas { get; set; } = new();

    public string CaminhoFoto { get; set; } = string.Empty;

    // Playlists do usuário logado, mostradas no popup "Adicionar à playlist"
    public List<PlaylistOpcaoViewModel> Playlists { get; set; } = new();
}

public class PlaylistOpcaoViewModel
{
    public int IdPlaylist { get; set; }
    public string Nome { get; set; } = string.Empty;
}
