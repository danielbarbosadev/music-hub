public class AlbumDetalhesViewModel
{
    public int IdAlbum { get; set; }
    public string NomeAlbum { get; set; } = string.Empty;
    public string NomeArtista { get; set; } = string.Empty;
    public bool Favoritado { get; set; }
    public List<FaixaViewModel> Faixas { get; set; } = new();

    public string CaminhoFoto { get; set; } = string.Empty;
}

public class FaixaViewModel
{
    public int Posicao { get; set; }
    public string NomeMusica { get; set; } = "";
    public string? LinkSpotify { get; set; }
}
