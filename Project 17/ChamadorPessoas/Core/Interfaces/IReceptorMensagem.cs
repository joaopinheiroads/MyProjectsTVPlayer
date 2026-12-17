using System;

namespace ChamadorPessoas.Core.Interfaces;

public interface IReceptorMensagem
{
    event Action<string> MensagemRecebida;

    event Action<string> FalhaAoEscutar;

    void Iniciar();
}