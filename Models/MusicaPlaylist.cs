using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class MusicaPlaylist
{
    public int IdMusica { get; set; }

    public int IdPlaylist { get; set; }

    public int Posicao { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Playlist IdPlaylistNavigation { get; set; } = null!;
}
