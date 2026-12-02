using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public string Genero { get; set; } = null!;

    public virtual Admin? Admin { get; set; }

    public virtual Ouvinte? Ouvinte { get; set; }
}
