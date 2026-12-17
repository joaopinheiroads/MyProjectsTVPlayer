using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Core.Interfaces
{
    public interface IFonteDeAtualizacao
    {
        Task<PacoteDeAtualizacao> ObterUltimoAsync();
        Task<string> BaixarAsync(PacoteDeAtualizacao pacote);
        void Descartar(string caminho);
    }
}
