using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public int IdArtista { get; set; }

    public int IdCategoria { get; set; }

    public string NomeAlbum { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public DateTime? DataLancamento { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Ouvinte> IdOuvinte { get; set; } = new List<Ouvinte>();
}
