public class PlaylistDetalhesViewModel
{
    
    public string NomePlaylist { get; set; } = string.Empty;
    public string NomeUsuario { get; set; } = string.Empty;
    public List<FaixaViewModel> Faixas { get; set; } = new();

    public List<PlaylistOpcaoViewModel> Playlists { get; set; } = new();
    public string? CaminhoFoto { get; set; }

}

public class FaixaViewModel
{
    public int IdMusica { get; set; }
    public int Posicao { get; set; }
    public string NomeMusica { get; set; } = "";
    public string? LinkSpotify { get; set; }
}