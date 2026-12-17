using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Core.Interfaces
{
    public interface IClienteDeAtivacao
    {
        Task<ResultadoDeAtivacao> AtivarAsync(string chave, string maquinaId);
    }
}
