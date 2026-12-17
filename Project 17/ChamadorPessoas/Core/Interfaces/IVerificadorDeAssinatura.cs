namespace ChamadorPessoas.Core.Interfaces
{
    public interface IVerificadorDeAssinatura
    {
        bool Confere(string texto, string assinatura);
    }
}
