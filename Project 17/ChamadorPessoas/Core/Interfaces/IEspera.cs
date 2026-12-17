using System;
using System.Threading.Tasks;


namespace ChamadorPessoas.Core.Interfaces;

public interface IEspera
{
    Task AguardarAsync(TimeSpan tempo);
}
