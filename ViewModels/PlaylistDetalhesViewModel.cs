public class PlaylistDetalhesViewModel
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = string.Empty;

    public string NomeUsuario { get; set; } = string.Empty;

    public string? CaminhoFoto { get; set; }

    public bool MinhaPlaylist { get; set; }

    public List<FaixaViewModel> Faixas { get; set; } = new();

    public List<PlaylistOpcaoViewModel> Playlists { get; set; } = new();

    public int IdOuvinte { get; set; }
}

public class FaixaViewModel
{
    public int IdMusica { get; set; }

    public int Posicao { get; set; }

    public string NomeMusica { get; set; } = string.Empty;

    public string? LinkSpotify { get; set; }
}