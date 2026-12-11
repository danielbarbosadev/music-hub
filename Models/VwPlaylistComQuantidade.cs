using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class VwPlaylistComQuantidade
{
    public int IdPlaylist { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CaminhoFoto { get; set; }

    public bool ExcluirPlaylist { get; set; }

    public DateTime DataCriacao { get; set; }

    public int IdOuvinte { get; set; }

    public int? QuantidadeMusicas { get; set; }
}
