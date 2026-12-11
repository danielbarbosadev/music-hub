using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
