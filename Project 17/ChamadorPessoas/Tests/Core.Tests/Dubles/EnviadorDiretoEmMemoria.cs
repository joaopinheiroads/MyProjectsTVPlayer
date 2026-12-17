using System.Collections.Generic;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Tests.Dubles;

public class EnviadorDiretoEmMemoria : IEnviadorDireto
{
    private readonly List<(string Endereco, string Mensagem)> _enviadas = new List<(string, string)>();

    public IReadOnlyList<(string Endereco, string Mensagem)> Enviadas => _enviadas;

    public void EnviarPara(string endereco, string mensagem)
    {
        _enviadas.Add((endereco, mensagem));
    }
}
