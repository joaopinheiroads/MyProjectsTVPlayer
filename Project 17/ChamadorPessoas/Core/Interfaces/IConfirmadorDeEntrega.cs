using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Core.Interfaces;

public interface IConfirmadorDeEntrega
{
    Task<ResultadoEntrega> AcompanharAsync(string mensagem);
}
