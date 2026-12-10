using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Ouvinte
{
    public int IdOuvinte { get; set; }

    public string? Celular { get; set; }

    public DateOnly? DataNascimento { get; set; }

    public string? CodVerifEmail { get; set; }

    public bool EmailVerificado { get; set; }

    public string TipoUsuario { get; set; } = null!;

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Seguidor> Seguidor { get; set; } = new List<Seguidor>();

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual ICollection<Album> IdAlbum { get; set; } = new List<Album>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
