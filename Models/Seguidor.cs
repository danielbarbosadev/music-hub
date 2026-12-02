using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Seguidor
{
    public int IdOuvinte { get; set; }

    public int IdArtista { get; set; }

    public DateOnly? DataSeguir { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
