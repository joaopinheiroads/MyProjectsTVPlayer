namespace ChamadorPessoas.Core.Interfaces;

public interface IEnviadorDireto
{
    void EnviarPara(string endereco, string mensagem);
}
