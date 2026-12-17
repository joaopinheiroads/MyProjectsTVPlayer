using System;
using System.Net;
using System.Net.Sockets;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Protocolo;
using ChamadorPessoas.Infra.Rede;

namespace ChamadorPessoas.Infra.Tests;

public class RedeUdpTests
{
    private static ConfiguracaoGuiche Configuracao(int portaSaida, int portaEntrada)
    {
        return new ConfiguracaoGuiche
        {
            Nome = "G1",
            Gateway = "127.0.0.1",
            PortaSaida = portaSaida.ToString(),
            PortaEntrada = portaEntrada.ToString()
        };
    }

    [Theory]
    [InlineData("pwd_spec;G1;Ana")]
    [InlineData("pwd_spec;G1;José")]
    [InlineData("comando_desconhecido")]
    [InlineData("pwd_reload;Ana")]
    public void Enviar_ComReceptorLocal_EntregaOMesmoTexto(string mensagem)
    {
        var porta = PortaLivre.Obter();
        var espera = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.MensagemRecebida += espera.Registrar;
        receptor.Iniciar();

        new EnviadorUdp(Configuracao(porta, 0)).Enviar(mensagem);

        Assert.Equal(mensagem, espera.Proxima());
    }

    [Fact]
    public void Enviar_Loopback_BytesNoFioSaoOsDeEncodingUnicode()
    {
        const string MENSAGEM = "pwd_spec;G1;Ana";
        var porta = PortaLivre.Obter();
        using var escuta = new UdpClient(porta);
        escuta.Client.ReceiveTimeout = 5000;

        new EnviadorUdp(Configuracao(porta, 0)).Enviar(MENSAGEM);

        var origem = new IPEndPoint(IPAddress.Any, 0);
        var bytes = escuta.Receive(ref origem);
        Assert.Equal(System.Text.Encoding.Unicode.GetBytes(MENSAGEM), bytes);
        Assert.Equal(MensagemPwd.ParaBytes(MENSAGEM), bytes);
    }

    [Fact]
    public void Iniciar_PortaOcupada_DisparaFalhaAoEscutarSemLancar()
    {
        var porta = PortaLivre.Obter();
        using var ocupante = new UdpClient(porta);
        var falhas = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.FalhaAoEscutar += falhas.Registrar;

        receptor.Iniciar();

        Assert.False(string.IsNullOrEmpty(falhas.Proxima()));
    }

    [Fact]
    public void Iniciar_PortaInvalida_DisparaFalhaAoEscutar()
    {
        var falhas = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(new ConfiguracaoGuiche { PortaEntrada = "abc" });
        receptor.FalhaAoEscutar += falhas.Registrar;

        receptor.Iniciar();

        Assert.Equal("Porta inválida: abc", falhas.Proxima());
    }

    [Fact]
    public void Iniciar_ChamadoDuasVezes_EntregaCadaMensagemUmaVez()
    {
        var porta = PortaLivre.Obter();
        var espera = new EsperaDeMensagem();
        var falhas = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.MensagemRecebida += espera.Registrar;
        receptor.FalhaAoEscutar += falhas.Registrar;
        receptor.Iniciar();
        receptor.Iniciar();

        new EnviadorUdp(Configuracao(porta, 0)).Enviar("pwd_spec;G1;Ana");

        Assert.Equal("pwd_spec;G1;Ana", espera.Proxima());
        Assert.True(espera.NadaRecebido(TimeSpan.FromMilliseconds(300)));
        Assert.True(falhas.NadaRecebido(TimeSpan.Zero));
    }

    [Fact]
    public void Parar_LiberaAPorta()
    {
        var porta = PortaLivre.Obter();
        var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.Iniciar();

        receptor.Parar();

        using var novo = new UdpClient(porta);
    }

    [Fact]
    public void Enviar_GatewayInvalido_PropagaFormatException()
    {
        var configuracao = new ConfiguracaoGuiche { Gateway = "", Broadcast = "192.168.0" };

        Assert.Throws<FormatException>(() => new EnviadorUdp(configuracao).Enviar("pwd_spec;G1;Ana"));
    }

    [Fact]
    public void Enviar_PortaDeSaidaInvalida_PropagaFormatException()
    {
        var configuracao = new ConfiguracaoGuiche { Gateway = "127.0.0.1", PortaSaida = "70000" };

        Assert.Throws<FormatException>(() => new EnviadorUdp(configuracao).Enviar("pwd_spec;G1;Ana"));
    }
}
