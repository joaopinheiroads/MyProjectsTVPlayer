using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Core.Interfaces
{
    public interface IRepositorioDeLicenca
    {
        LicencaAtivada Carregar();

        void Salvar(LicencaAtivada licenca);
    }
}
