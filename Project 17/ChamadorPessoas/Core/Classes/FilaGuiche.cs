using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChamadorPessoas.Core.Classes
{
    public class FilaGuiche
    {
        public List<Pessoa> Aguardando { get; set; } = new List<Pessoa>();

        public Pessoa EmAtendimento { get; set; }
    }
}
