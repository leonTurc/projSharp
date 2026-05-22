using System;
using System.Collections.Generic;
using System.Text;

namespace gui.DTO
{
    public class UsuarioDTO
    {
        public int id { get; set; }

        public string nome { get; set; } = string.Empty;
        public string login { get; set; } = string.Empty;
        public string senha { get; set; } = string.Empty;
    }
}
