using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Formulario;
using ChamadorPessoas.Core.Interfaces;
using ChamadorPessoas.Core.Protocolo;
using ChamadorPessoas.Core.Servicos;
using ChamadorPessoas.Infra.Rede;
using ChamadorPessoas.Infra.Tempo;

namespace ChamadorPessoas.Infra.Tests;

public class ConfirmacaoRedeTests
{
    private static readonly TimeSpan LIMITE = TimeSpan.FromSeconds(5);

    private static ConfiguracaoGuiche Configuracao(int portaSaida, int portaEntrada)
    {
        return new ConfiguracaoGuiche
        {
            Nome = "G1",
            Gateway = "10.255.255.1",
            PortaSaida = portaSaida.ToString(),
            PortaEntrada = portaEntrada.ToString()
        };
    }

    private sealed class AvisoMudo : IAvisoSonoro
    {
        public bool VozLigada { get; set; }

        public bool SinalLigado { get; set; }

        public string Rotulo { get; set; }

        public void Anunciar(string nome, string guiche)
        {
        }
    }

    [Fact]
    public void Receptor_entrega_o_texto_e_o_ip_de_origem()
    {
        var porta = PortaLivre.Obter();
        var recebidas = new EsperaDeMensagem();
        var origens = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.MensagemRecebidaDe += (texto, origem) =>
        {
            recebidas.Registrar(texto);
            origens.Registrar(origem);
        };
        receptor.Iniciar();

        new EnviadorUdp(new ConfiguracaoGuiche { Gateway = "127.0.0.1", PortaSaida = porta.ToString() }).Enviar("pwd_spec;G1;Ana");

        Assert.Equal("pwd_spec;G1;Ana", recebidas.Proxima());
        Assert.Equal("127.0.0.1", origens.Proxima());
    }

    [Fact]
    public void Receptor_continua_entregando_o_evento_antigo_so_com_o_texto()
    {
        var porta = PortaLivre.Obter();
        var espera = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.MensagemRecebida += espera.Registrar;
        receptor.MensagemRecebidaDe += (texto, origem) => { };
        receptor.Iniciar();

        new EnviadorUdp(new ConfiguracaoGuiche { Gateway = "127.0.0.1", PortaSaida = porta.ToString() }).Enviar("pwd_spec;G1;Ana");

        Assert.Equal("pwd_spec;G1;Ana", espera.Proxima());
    }

    [Fact]
    public void EnviarPara_entrega_ao_ip_informado_e_nao_ao_do_config()
    {
        var porta = PortaLivre.Obter();
        var espera = new EsperaDeMensagem();
        using var receptor = new ReceptorUdp(Configuracao(0, porta));
        receptor.MensagemRecebida += espera.Registrar;
        receptor.Iniciar();

        new EnviadorUdp(Configuracao(porta, 0)).EnviarPara("127.0.0.1", "pwd_ack;G1;Ana");

        Assert.Equal("pwd_ack;G1;Ana", espera.Proxima());
    }

    [Fact]
    public void EnviarPara_endereco_invalido_propaga_FormatException()
    {
        Assert.Throws<FormatException>(() => new EnviadorUdp(Configuracao(5001, 0)).EnviarPara("abc", "pwd_ack;G1;Ana"));
    }

    [Fact]
    public void EnviarPara_porta_de_saida_invalida_propaga_FormatException()
    {
        var configuracao = new ConfiguracaoGuiche { PortaSaida = "70000" };

        Assert.Throws<FormatException>(() => new EnviadorUdp(configuracao).EnviarPara("127.0.0.1", "pwd_ack;G1;Ana"));
    }

    [Fact]
    public void Agendador_executa_a_acao_depois_do_atraso()
    {
        using var executou = new ManualResetEventSlim(false);

        new AgendadorComTarefa().Depois(TimeSpan.FromMilliseconds(300), executou.Set);

        Assert.False(executou.IsSet);
        Assert.True(executou.Wait(LIMITE));
    }

    [Fact]
    public void Chamada_enviada_ao_painel_volta_como_ack_ao_guiche()
    {
        var portaDoPainel = PortaLivre.Obter();
        var portaDoGuiche = PortaLivre.Obter();
        var configuracaoDoPainel = Configuracao(portaDoGuiche, portaDoPainel);
        var controlador = new ControladorPainel(new AvisoMudo());
        var respondedor = new RespondedorDeConfirmacao(controlador, new EnviadorUdp(configuracaoDoPainel), new AgendadorComTarefa());
        using var painel = new ReceptorUdp(configuracaoDoPainel);
        painel.MensagemRecebidaDe += respondedor.Responder;
        painel.Iniciar();
        using var guiche = new UdpClient(portaDoGuiche);
        guiche.Client.ReceiveTimeout = (int)LIMITE.TotalMilliseconds;

        var chamada = MensagemPwd.ParaBytes("pwd_spec;G1;Ana");
        guiche.Send(chamada, chamada.Length, "127.0.0.1", portaDoPainel);

        var origem = new IPEndPoint(IPAddress.Any, 0);
        var bytes = guiche.Receive(ref origem);
        Assert.Equal("pwd_ack;G1;Ana", MensagemPwd.DeBytes(bytes, bytes.Length));
    }
}
