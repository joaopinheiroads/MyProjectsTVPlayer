using System;
using System.Linq;
using ChamadorPessoas.Core.Formulario;
using ChamadorPessoas.Core.Servicos;
using ChamadorPessoas.Core.Tests.Dubles;

namespace ChamadorPessoas.Core.Tests;

public class RespondedorDeConfirmacaoTests
{
    private static readonly TimeSpan ATRASO = TimeSpan.FromMilliseconds(80);

    private readonly EnviadorDiretoEmMemoria _envio = new EnviadorDiretoEmMemoria();
    private readonly AgendadorManual _agendador = new AgendadorManual();
    private readonly ControladorPainel _controlador = new ControladorPainel(new AvisoSonoroEmMemoria());

    private RespondedorDeConfirmacao CriarRespondedor()
    {
        return new RespondedorDeConfirmacao(_controlador, _envio, _agendador, () => ATRASO);
    }

    [Fact]
    public void Construtor_com_argumento_nulo_lanca_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new RespondedorDeConfirmacao(null, _envio, _agendador));
        Assert.Throws<ArgumentNullException>(() => new RespondedorDeConfirmacao(_controlador, null, _agendador));
        Assert.Throws<ArgumentNullException>(() => new RespondedorDeConfirmacao(_controlador, _envio, null));
        Assert.Throws<ArgumentNullException>(() => new RespondedorDeConfirmacao(_controlador, _envio, _agendador, null));
    }

    [Fact]
    public void Chamada_valida_agenda_o_ack_com_o_atraso_sorteado()
    {
        CriarRespondedor().Responder("pwd_spec;G1;Ana", "192.168.0.10");

        var pendente = Assert.Single(_agendador.Pendentes);
        Assert.Equal(ATRASO, pendente.Atraso);
    }

    [Fact]
    public void Nada_e_enviado_antes_do_atraso_vencer()
    {
        CriarRespondedor().Responder("pwd_spec;G1;Ana", "192.168.0.10");

        Assert.Empty(_envio.Enviadas);
    }

    [Fact]
    public void Quando_o_atraso_vence_o_ack_vai_ao_endereco_de_origem()
    {
        CriarRespondedor().Responder("pwd_spec;G1;Ana", "192.168.0.10");

        _agendador.ExecutarPendentes();

        var enviada = Assert.Single(_envio.Enviadas);
        Assert.Equal("192.168.0.10", enviada.Endereco);
        Assert.Equal("pwd_ack;G1;Ana", enviada.Mensagem);
    }

    [Fact]
    public void Rechamada_tambem_e_confirmada()
    {
        CriarRespondedor().Responder("pwd_reload;Ana;G1", "192.168.0.10");

        _agendador.ExecutarPendentes();

        Assert.Equal("pwd_ack;G1;Ana", Assert.Single(_envio.Enviadas).Mensagem);
    }

    [Fact]
    public void Duplicata_tambem_e_confirmada()
    {
        _controlador.Processar("pwd_spec;G1;Ana");
        Assert.Equal(ResultadoMensagem.Duplicada, _controlador.Processar("pwd_spec;G1;Ana"));

        CriarRespondedor().Responder("pwd_spec;G1;Ana", "192.168.0.10");
        _agendador.ExecutarPendentes();

        Assert.Equal("pwd_ack;G1;Ana", Assert.Single(_envio.Enviadas).Mensagem);
    }

    [Theory]
    [InlineData("pwd_spec;G1;")]
    [InlineData("pwd_reset")]
    [InlineData("pwd_ack;G1;Ana")]
    [InlineData("lixo")]
    [InlineData("")]
    [InlineData(null)]
    public void Mensagem_que_o_painel_ignora_nao_agenda_nem_envia(string mensagem)
    {
        CriarRespondedor().Responder(mensagem, "192.168.0.10");
        _agendador.ExecutarPendentes();

        Assert.Empty(_agendador.Pendentes);
        Assert.Empty(_envio.Enviadas);
    }

    [Fact]
    public void Atraso_padrao_fica_entre_zero_e_o_maximo()
    {
        var respondedor = new RespondedorDeConfirmacao(_controlador, _envio, _agendador);

        for (var i = 0; i < 300; i++)
        {
            respondedor.Responder("pwd_spec;G1;Ana", "192.168.0.10");
        }

        var atrasos = _agendador.Pendentes.Select(p => p.Atraso.TotalMilliseconds).ToList();
        Assert.All(atrasos, atraso => Assert.InRange(atraso, 0, RespondedorDeConfirmacao.ATRASO_MAXIMO_EM_MS));
        Assert.True(atrasos.Distinct().Count() > 1);
    }
}
