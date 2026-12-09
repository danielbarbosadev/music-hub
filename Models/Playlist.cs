using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public bool ExcluirPlaylist { get; set; }

    public DateTime DataCriacao { get; set; }

    public virtual ICollection<MusicaPlaylist> MusicaPlaylist { get; set; } = new List<MusicaPlaylist>();
}
