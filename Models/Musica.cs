using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public int IdArtista { get; set; }

    public int? IdAlbum { get; set; }

    public int IdCategoria { get; set; }

    public string NomeMusica { get; set; } = null!;

    public string? CaminhoAudio { get; set; }

    public string? CaminhoFoto { get; set; }

    public DateTime? DataLancamento { get; set; }

    public virtual Album? Album { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<MusicaPlaylist> MusicaPlaylist { get; set; } = new List<MusicaPlaylist>();

    public virtual ICollection<Ouvinte> IdOuvinte { get; set; } = new List<Ouvinte>();
}
