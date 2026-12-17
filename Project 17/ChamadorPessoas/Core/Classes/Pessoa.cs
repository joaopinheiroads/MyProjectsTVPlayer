using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChamadorPessoas.Core.Classes
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public TipoAtendimento Tipo { get; set; }
        public DateTime CadastradaEm { get; set; }
    }
}
