using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public int IdOuvinte { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public string? Descricao { get; set; }

    public bool Excluida { get; set; }

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;

    public virtual ICollection<MusicaPlaylist> MusicaPlaylist { get; set; } = new List<MusicaPlaylist>();
}
