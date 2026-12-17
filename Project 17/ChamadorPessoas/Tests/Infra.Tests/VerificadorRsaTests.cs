using System;
using System.Security.Cryptography;
using System.Text;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Infra.Licenca;

namespace ChamadorPessoas.Infra.Tests;

public class VerificadorRsaTests : IDisposable
{
    private const string TEXTO = "7|abc123|2026-12-01T09:00:00|";

    private readonly RSACryptoServiceProvider _par = ParNovo();

    private static RSACryptoServiceProvider ParNovo()
    {
        var rsa = new RSACryptoServiceProvider(2048);
        rsa.PersistKeyInCsp = false;
        return rsa;
    }

    public void Dispose()
    {
        _par.Dispose();
    }

    private string ChavePublica()
    {
        return _par.ToXmlString(false);
    }

    private static string AssinarComoOADM(RSACryptoServiceProvider par, string texto)
    {
        return Convert.ToBase64String(par.SignData(Encoding.UTF8.GetBytes(texto), "SHA256"));
    }

    [Fact]
    public void Confere_assinatura_feita_como_o_ADM_assina()
    {
        var verificador = new VerificadorRsa(ChavePublica());

        Assert.True(verificador.Confere(TEXTO, AssinarComoOADM(_par, TEXTO)));
    }

    [Fact]
    public void Confere_recusa_texto_alterado()
    {
        var verificador = new VerificadorRsa(ChavePublica());

        Assert.False(verificador.Confere(TEXTO + "x", AssinarComoOADM(_par, TEXTO)));
    }

    [Fact]
    public void Confere_recusa_assinatura_de_outra_chave()
    {
        using var outroPar = ParNovo();
        var verificador = new VerificadorRsa(ChavePublica());

        Assert.False(verificador.Confere(TEXTO, AssinarComoOADM(outroPar, TEXTO)));
    }

    [Fact]
    public void Confere_recusa_assinatura_que_nao_e_base64_nem_tem_tamanho_certo()
    {
        var verificador = new VerificadorRsa(ChavePublica());

        Assert.False(verificador.Confere(TEXTO, "isto nao e base64!"));
        Assert.False(verificador.Confere(TEXTO, Convert.ToBase64String(new byte[] { 1, 2, 3 })));
    }

    [Fact]
    public void Confere_recusa_texto_ou_assinatura_vazios()
    {
        var verificador = new VerificadorRsa(ChavePublica());

        Assert.False(verificador.Confere(string.Empty, "QUJD"));
        Assert.False(verificador.Confere(TEXTO, "  "));
        Assert.False(verificador.Confere(TEXTO, null));
    }

    [Fact]
    public void Construtor_com_chave_invalida_falha_logo()
    {
        Assert.Throws<ArgumentNullException>(() => new VerificadorRsa(null));
        Assert.ThrowsAny<Exception>(() => new VerificadorRsa("isto nao e uma chave"));
    }

    [Fact]
    public void Licenca_assinada_pelo_texto_da_propria_classe_confere()
    {
        var licenca = new LicencaAtivada
        {
            TerminalId = 7,
            MaquinaId = "abc123",
            EmitidaEm = new DateTime(2026, 12, 1, 9, 0, 0),
            ValidaAte = new DateTime(2027, 1, 2, 3, 4, 5)
        };
        licenca.Assinatura = AssinarComoOADM(_par, licenca.TextoAssinado());

        Assert.True(new VerificadorRsa(ChavePublica()).Confere(licenca.TextoAssinado(), licenca.Assinatura));
    }
}
