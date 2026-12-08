public class AlbumDetalhesViewModel
{
    public int IdAlbum { get; set; }
    public string NomeAlbum { get; set; } = string.Empty;
    public string NomeArtista { get; set; } = string.Empty;
    public bool Favoritado { get; set; }
    public List<FaixaViewModel> Faixas { get; set; } = new();
}
