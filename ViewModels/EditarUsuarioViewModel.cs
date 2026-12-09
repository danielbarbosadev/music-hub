using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace music_hub.ViewModels
{
    public class EditarUsuarioViewModel
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string CaminhoFoto { get; set; }
        public string Celular { get; set; }
    }
}