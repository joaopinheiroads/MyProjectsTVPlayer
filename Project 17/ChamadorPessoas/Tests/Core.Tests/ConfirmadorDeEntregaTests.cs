using System;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Servicos;
using ChamadorPessoas.Core.Tests.Dubles;

namespace ChamadorPessoas.Core.Tests;

public class ConfirmadorDeEntregaTests
{
    private const string CHAMADA = "pwd_spec;G1;Ana";
    private const string ACK = "pwd_ack;G1;Ana";
    private const string PAINEL_A = "192.168.0.10";
    private const string PAINEL_B = "192.168.0.11";

    private readonly EnviadorEmMemoria _enviador = new EnviadorEmMemoria();
    private readonly EnviadorDiretoEmMemoria _direto = new EnviadorDiretoEmMemoria();
    private readonly EsperaScriptada _espera = new EsperaScriptada();
    private DateTime _agora = new DateTime(2026, 11, 24, 10, 0, 0);

    private ConfirmadorDeEntrega Criar()
    {
        return new ConfirmadorDeEntrega(_enviador, _direto, _espera, () => _agora, TimeSpan.FromMilliseconds(100));
    }

    private ConfirmadorDeEntrega CriarComPaineisConhecidos(params string[] paineis)
    {
        var confirmador = Criar();
        foreach (var painel in paineis)
        {
            confirmador.Registrar("pwd_ack;G1;Zeca", painel);
        }

        return confirmador;
    }

    [Fact]
    public void Construtor_com_argumento_nulo_lanca_ArgumentNullException()
    {
        var espera = TimeSpan.FromMilliseconds(100);

        Assert.Throws<ArgumentNullException>(() => new ConfirmadorDeEntrega(null, _direto, _espera, () => _agora, espera));
        Assert.Throws<ArgumentNullException>(() => new ConfirmadorDeEntrega(_enviador, null, _espera, () => _agora, espera));
        Assert.Throws<ArgumentNullException>(() => new ConfirmadorDeEntrega(_enviador, _direto, null, () => _agora, espera));
        Assert.Throws<ArgumentNullException>(() => new ConfirmadorDeEntrega(_enviador, _direto, _espera, null, espera));
    }

    [Fact]
    public async Task Sem_painel_conhecido_e_com_resposta_confirma_sem_reenviar()
    {
        var confirmador = Criar();
        _espera.AoAguardar(() => confirmador.Registrar(ACK, PAINEL_A));

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(EstadoEntrega.Confirmada, resultado.Estado);
        Assert.Equal(1, resultado.Confirmados);
        Assert.Empty(_enviador.Enviadas);
        Assert.Empty(_direto.Enviadas);
        Assert.Equal(1, _espera.Chamadas);
    }

    [Fact]
    public async Task Todos_os_conhecidos_respondem_e_nada_e_reenviado()
    {
        var confirmador = CriarComPaineisConhecidos(PAINEL_A, PAINEL_B);
        _espera.AoAguardar(() =>
        {
            confirmador.Registrar(ACK, PAINEL_A);
            confirmador.Registrar(ACK, PAINEL_B);
        });

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(EstadoEntrega.Confirmada, resultado.Estado);
        Assert.Equal(2, resultado.Confirmados);
        Assert.Empty(_enviador.Enviadas);
        Assert.Empty(_direto.Enviadas);
        Assert.Equal(1, _espera.Chamadas);
    }

    [Fact]
    public async Task Painel_que_faltou_recebe_reenvio_direto_so_ele()
    {
        var confirmador = CriarComPaineisConhecidos(PAINEL_A, PAINEL_B);
        _espera.AoAguardar(() => confirmador.Registrar(ACK, PAINEL_A));
        _espera.AoAguardar(() => confirmador.Registrar(ACK, PAINEL_B));

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        var reenvio = Assert.Single(_direto.Enviadas);
        Assert.Equal(PAINEL_B, reenvio.Endereco);
        Assert.Equal(CHAMADA, reenvio.Mensagem);
        Assert.Empty(_enviador.Enviadas);
        Assert.Equal(EstadoEntrega.Confirmada, resultado.Estado);
        Assert.Equal(2, resultado.Confirmados);
        Assert.Equal(2, _espera.Chamadas);
    }

    [Fact]
    public async Task Painel_que_continua_sem_responder_vira_resultado_parcial()
    {
        var confirmador = CriarComPaineisConhecidos(PAINEL_A, PAINEL_B);
        _espera.AoAguardar(() => confirmador.Registrar(ACK, PAINEL_A));

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(EstadoEntrega.Parcial, resultado.Estado);
        Assert.Equal(1, resultado.Confirmados);
        Assert.Equal(PAINEL_B, Assert.Single(resultado.Faltantes));
        Assert.Equal("Painel 192.168.0.11 não confirmou.", resultado.Texto);
    }

    [Fact]
    public async Task Sem_painel_conhecido_e_sem_resposta_reenvia_por_broadcast_uma_vez()
    {
        var confirmador = Criar();

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(CHAMADA, Assert.Single(_enviador.Enviadas));
        Assert.Empty(_direto.Enviadas);
        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
        Assert.Equal(2, _espera.Chamadas);
    }

    [Fact]
    public async Task Resposta_que_so_chega_depois_do_broadcast_confirma()
    {
        var confirmador = Criar();
        _espera.AoAguardar(() => { });
        _espera.AoAguardar(() => confirmador.Registrar(ACK, PAINEL_A));

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Single(_enviador.Enviadas);
        Assert.Equal(EstadoEntrega.Confirmada, resultado.Estado);
        Assert.Equal(1, resultado.Confirmados);
    }

    [Fact]
    public async Task Painel_conhecido_que_nunca_responde_vira_sem_resposta_e_nao_parcial()
    {
        var confirmador = CriarComPaineisConhecidos(PAINEL_A);

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(PAINEL_A, Assert.Single(_direto.Enviadas).Endereco);
        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
        Assert.Equal(ResultadoEntrega.TEXTO_SEM_RESPOSTA, resultado.Texto);
    }

    [Fact]
    public async Task Confirmacao_de_outra_pessoa_nao_conta()
    {
        var confirmador = Criar();
        _espera.AoAguardar(() => confirmador.Registrar("pwd_ack;G1;Bia", PAINEL_A));

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Single(_enviador.Enviadas);
        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
    }

    [Fact]
    public async Task Confirmacao_de_outro_guiche_nao_conta()
    {
        var confirmador = Criar();
        _espera.AoAguardar(() => confirmador.Registrar("pwd_ack;G2;Ana", PAINEL_A));

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
    }

    [Fact]
    public async Task Confirmacao_antiga_da_mesma_chamada_nao_conta()
    {
        var confirmador = Criar();
        confirmador.Registrar(ACK, PAINEL_A);
        _agora = _agora.AddSeconds(5);

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
        Assert.Equal(PAINEL_A, Assert.Single(_direto.Enviadas).Endereco);
    }

    [Fact]
    public async Task Confirmacao_um_instante_antes_do_inicio_ainda_conta()
    {
        var confirmador = Criar();
        confirmador.Registrar(ACK, PAINEL_A);
        _agora = _agora.AddMilliseconds(500);

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Equal(EstadoEntrega.Confirmada, resultado.Estado);
        Assert.Empty(_enviador.Enviadas);
        Assert.Empty(_direto.Enviadas);
    }

    [Fact]
    public async Task Painel_nao_visto_alem_da_validade_deixa_de_ser_esperado()
    {
        var confirmador = CriarComPaineisConhecidos(PAINEL_A);
        _agora = _agora.Add(ConfirmadorDeEntrega.VALIDADE_DO_PAINEL).AddMinutes(1);

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Empty(_direto.Enviadas);
        Assert.Single(_enviador.Enviadas);
        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
    }

    [Theory]
    [InlineData("pwd_reload;Ana;G1")]
    [InlineData("pwd_ack;G1;Ana")]
    [InlineData("lixo")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Mensagem_que_nao_e_chamada_nao_e_verificada(string mensagem)
    {
        var resultado = await Criar().AcompanharAsync(mensagem);

        Assert.Equal(EstadoEntrega.NaoVerificada, resultado.Estado);
        Assert.Equal(0, _espera.Chamadas);
        Assert.Empty(_enviador.Enviadas);
    }

    [Theory]
    [InlineData("lixo")]
    [InlineData("pwd_spec;G1;Ana")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Registrar_ignora_o_que_nao_e_pwd_ack(string mensagem)
    {
        var confirmador = Criar();
        confirmador.Registrar(mensagem, PAINEL_A);

        var resultado = await confirmador.AcompanharAsync(CHAMADA);

        Assert.Empty(_direto.Enviadas);
        Assert.Equal(EstadoEntrega.SemResposta, resultado.Estado);
    }
}
