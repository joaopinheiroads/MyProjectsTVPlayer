using System;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Tests.Dubles;

public class RepositorioDeLicencaEmMemoria : IRepositorioDeLicenca
{
    public LicencaAtivada Guardada { get; set; }

    public bool FalhaAoCarregar { get; set; }

    public int Gravacoes { get; private set; }

    public LicencaAtivada Carregar()
    {
        if (FalhaAoCarregar)
        {
            throw new InvalidOperationException("arquivo ilegivel");
        }

        return Guardada;
    }

    public void Salvar(LicencaAtivada licenca)
    {
        Guardada = licenca;
        Gravacoes++;
    }
}

public class ClienteDeAtivacaoEmMemoria : IClienteDeAtivacao
{
    public ResultadoDeAtivacao Resposta { get; set; }

    public bool FalhaDeRede { get; set; }

    public string ChaveRecebida { get; private set; }

    public string MaquinaRecebida { get; private set; }

    public Task<ResultadoDeAtivacao> AtivarAsync(string chave, string maquinaId)
    {
        ChaveRecebida = chave;
        MaquinaRecebida = maquinaId;
        if (FalhaDeRede)
        {
            throw new InvalidOperationException("sem rede");
        }

        return Task.FromResult(Resposta);
    }
}

public class VerificadorDeAssinaturaFalso : IVerificadorDeAssinatura
{
    public const string ASSINATURA_BOA = "assinatura-boa";

    public bool Confere(string texto, string assinatura)
    {
        return assinatura == ASSINATURA_BOA;
    }
}

public class IdentificadorDeMaquinaFixo : IIdentificadorDeMaquina
{
    public const string MAQUINA = "MAQUINA-A";

    public string Obter()
    {
        return MAQUINA;
    }
}

public class IdentificadorDeMaquinaQueFalha : IIdentificadorDeMaquina
{
    public string Obter()
    {
        throw new InvalidOperationException("sem MachineGuid");
    }
}
