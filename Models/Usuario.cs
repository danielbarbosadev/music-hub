using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    public string? CaminhoFoto { get; set; }

    public bool Excluido { get; set; }

    public short Idade { get; set; }

    public string Genero { get; set; } = null!;

    public string TipoUsuario { get; set; } = null!;

    public virtual ICollection<Admin> Admin { get; set; } = new List<Admin>();

    public virtual ICollection<Ouvinte> Ouvinte { get; set; } = new List<Ouvinte>();
}
