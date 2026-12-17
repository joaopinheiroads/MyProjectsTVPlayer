using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Tests.Dubles;

public class EsperaScriptada : IEspera
{
    private readonly Queue<Action> _durante = new Queue<Action>();

    public int Chamadas { get; private set; }

    public void AoAguardar(Action acao)
    {
        _durante.Enqueue(acao);
    }

    public Task AguardarAsync(TimeSpan tempo)
    {
        Chamadas++;
        if (_durante.Count > 0)
        {
            _durante.Dequeue()();
        }

        return Task.FromResult(0);
    }
}
