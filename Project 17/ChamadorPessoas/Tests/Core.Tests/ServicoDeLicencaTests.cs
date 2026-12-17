using System;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Servicos;
using ChamadorPessoas.Core.Tests.Dubles;

namespace ChamadorPessoas.Core.Tests;

public class ServicoDeLicencaTests
{
    private static readonly DateTime AGORA = new DateTime(2026, 12, 2, 10, 0, 0);

    private readonly RepositorioDeLicencaEmMemoria _repositorio = new RepositorioDeLicencaEmMemoria();
    private readonly ClienteDeAtivacaoEmMemoria _cliente = new ClienteDeAtivacaoEmMemoria();
    private readonly VerificadorDeAssinaturaFalso _verificador = new VerificadorDeAssinaturaFalso();
    private readonly IdentificadorDeMaquinaFixo _identificador = new IdentificadorDeMaquinaFixo();

    private ServicoDeLicenca CriarServico(bool obrigatoria = true)
    {
        return new ServicoDeLicenca(_repositorio, _cliente, _verificador, _identificador, () => AGORA, obrigatoria);
    }

    private static LicencaAtivada LicencaBoa()
    {
        return new LicencaAtivada
        {
            TerminalId = 7,
            MaquinaId = IdentificadorDeMaquinaFixo.MAQUINA,
            EmitidaEm = new DateTime(2026, 12, 1, 9, 0, 0),
            ValidaAte = null,
            Assinatura = VerificadorDeAssinaturaFalso.ASSINATURA_BOA
        };
    }

    [Fact]
    public void Construtor_com_dependencia_nula_lanca_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new ServicoDeLicenca(null, _cliente, _verificador, _identificador));
        Assert.Throws<ArgumentNullException>(() => new ServicoDeLicenca(_repositorio, null, _verificador, _identificador));
        Assert.Throws<ArgumentNullException>(() => new ServicoDeLicenca(_repositorio, _cliente, null, _identificador));
        Assert.Throws<ArgumentNullException>(() => new ServicoDeLicenca(_repositorio, _cliente, _verificador, null));
        Assert.Throws<ArgumentNullException>(() => new ServicoDeLicenca(_repositorio, _cliente, _verificador, _identificador, null, true));
    }

    [Fact]
    public void Licenca_desligada_libera_mesmo_sem_arquivo()
    {
        var servico = CriarServico(obrigatoria: false);

        Assert.False(servico.Obrigatoria);
        Assert.True(servico.Verificar().Liberado);
    }

    [Fact]
    public void Construtor_curto_segue_a_regra_da_build()
    {
        var servico = new ServicoDeLicenca(_repositorio, _cliente, _verificador, _identificador);

        Assert.Equal(RegraDeLicenca.OBRIGATORIA, servico.Obrigatoria);
    }

    [Fact]
    public void Obrigatoria_sem_arquivo_pede_ativacao()
    {
        var resultado = CriarServico().Verificar();

        Assert.Equal(EstadoDeLicenca.SemLicenca, resultado.Estado);
        Assert.Equal(ResultadoDeLicenca.MENSAGEM_SEM_LICENCA, resultado.Mensagem);
    }

    [Fact]
    public void Obrigatoria_com_arquivo_ilegivel_pede_ativacao()
    {
        _repositorio.FalhaAoCarregar = true;

        Assert.Equal(EstadoDeLicenca.SemLicenca, CriarServico().Verificar().Estado);
    }

    [Fact]
    public void Obrigatoria_com_licenca_boa_libera()
    {
        _repositorio.Guardada = LicencaBoa();

        Assert.True(CriarServico().Verificar().Liberado);
    }

    [Fact]
    public void Assinatura_que_nao_confere_e_recusada()
    {
        var licenca = LicencaBoa();
        licenca.Assinatura = "adulterada";
        _repositorio.Guardada = licenca;

        Assert.Equal(EstadoDeLicenca.AssinaturaInvalida, CriarServico().Verificar().Estado);
    }

    [Fact]
    public void Licenca_de_outro_dispositivo_e_recusada()
    {
        var licenca = LicencaBoa();
        licenca.MaquinaId = "MAQUINA-B";
        _repositorio.Guardada = licenca;

        Assert.Equal(EstadoDeLicenca.OutroDispositivo, CriarServico().Verificar().Estado);
    }

    [Fact]
    public void Licenca_com_validade_vencida_expira_e_no_futuro_libera()
    {
        var licenca = LicencaBoa();
        _repositorio.Guardada = licenca;

        licenca.ValidaAte = AGORA;
        Assert.Equal(EstadoDeLicenca.Expirada, CriarServico().Verificar().Estado);

        licenca.ValidaAte = AGORA.AddDays(1);
        Assert.True(CriarServico().Verificar().Liberado);
    }

    [Fact]
    public void Obrigatoria_sem_conseguir_identificar_a_maquina_pede_ativacao_em_vez_de_quebrar()
    {
        _repositorio.Guardada = LicencaBoa();
        var servico = new ServicoDeLicenca(_repositorio, _cliente, _verificador, new IdentificadorDeMaquinaQueFalha(), () => AGORA, true);

        Assert.Equal(EstadoDeLicenca.SemLicenca, servico.Verificar().Estado);
    }

    [Fact]
    public async Task Ativar_com_chave_vazia_nem_chama_o_servidor()
    {
        var resultado = await CriarServico().AtivarAsync("   ");

        Assert.False(resultado.Sucesso);
        Assert.Equal(ServicoDeLicenca.CHAVE_VAZIA, resultado.Mensagem);
        Assert.Null(_cliente.ChaveRecebida);
    }

    [Fact]
    public async Task Ativar_com_sucesso_grava_a_licenca_e_envia_chave_e_maquina()
    {
        _cliente.Resposta = ResultadoDeAtivacao.Ok(LicencaBoa());

        var resultado = await CriarServico().AtivarAsync("  ABCDE-FGHJK-LMNPQ-RSTUV  ");

        Assert.True(resultado.Sucesso);
        Assert.Equal("ABCDE-FGHJK-LMNPQ-RSTUV", _cliente.ChaveRecebida);
        Assert.Equal(IdentificadorDeMaquinaFixo.MAQUINA, _cliente.MaquinaRecebida);
        Assert.Equal(1, _repositorio.Gravacoes);
        Assert.True(CriarServico().Verificar().Liberado);
    }

    [Fact]
    public async Task Ativar_recusada_pelo_servidor_devolve_a_mensagem_e_nao_grava()
    {
        _cliente.Resposta = ResultadoDeAtivacao.Falha("Chave inválida.");

        var resultado = await CriarServico().AtivarAsync("ABCDE");

        Assert.False(resultado.Sucesso);
        Assert.Equal("Chave inválida.", resultado.Mensagem);
        Assert.Equal(0, _repositorio.Gravacoes);
    }

    [Fact]
    public async Task Ativar_com_resposta_assinada_errada_ou_de_outra_maquina_nao_grava()
    {
        var assinaturaRuim = LicencaBoa();
        assinaturaRuim.Assinatura = "adulterada";
        _cliente.Resposta = ResultadoDeAtivacao.Ok(assinaturaRuim);
        var primeira = await CriarServico().AtivarAsync("ABCDE");

        var outraMaquina = LicencaBoa();
        outraMaquina.MaquinaId = "MAQUINA-B";
        _cliente.Resposta = ResultadoDeAtivacao.Ok(outraMaquina);
        var segunda = await CriarServico().AtivarAsync("ABCDE");

        Assert.Equal(ServicoDeLicenca.RESPOSTA_INVALIDA, primeira.Mensagem);
        Assert.Equal(ServicoDeLicenca.RESPOSTA_INVALIDA, segunda.Mensagem);
        Assert.Equal(0, _repositorio.Gravacoes);
    }

    [Fact]
    public async Task Ativar_sem_rede_devolve_falha_com_o_motivo()
    {
        _cliente.FalhaDeRede = true;

        var resultado = await CriarServico().AtivarAsync("ABCDE");

        Assert.False(resultado.Sucesso);
        Assert.Equal(ServicoDeLicenca.PREFIXO_FALHA + "sem rede", resultado.Mensagem);
        Assert.Equal(0, _repositorio.Gravacoes);
    }

    [Fact]
    public void Texto_assinado_segue_o_formato_do_ADM()
    {
        var licenca = LicencaBoa();

        Assert.Equal("7|MAQUINA-A|2026-12-01T09:00:00|", licenca.TextoAssinado());

        licenca.ValidaAte = new DateTime(2027, 1, 2, 3, 4, 5);
        Assert.Equal("7|MAQUINA-A|2026-12-01T09:00:00|2027-01-02T03:04:05", licenca.TextoAssinado());
    }
}
