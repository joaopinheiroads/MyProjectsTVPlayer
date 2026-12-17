using System.Collections.Generic;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Tests.Dubles;

public class EnviadorEmMemoria : IEnviadorMensagem
{
    private readonly List<string> _enviadas = new List<string>();

    public IReadOnlyList<string> Enviadas => _enviadas;

    public void Enviar(string mensagem)
    {
        _enviadas.Add(mensagem);
    }
}
