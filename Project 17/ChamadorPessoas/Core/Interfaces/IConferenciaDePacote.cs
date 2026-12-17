namespace ChamadorPessoas.Core.Interfaces
{
    public interface IConferenciaDePacote
    {
        bool Confere(string caminho, string sha256Esperado);
    }
}
