namespace music_hub.ViewModels
{
    public class UsuarioGerenciarViewModel
    {
        public int IdUsuario { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }

        public string? CaminhoFoto { get; set; }

        public string TipoUsuario { get; set; } = string.Empty;

        public bool Excluido { get; set; }
    }
}