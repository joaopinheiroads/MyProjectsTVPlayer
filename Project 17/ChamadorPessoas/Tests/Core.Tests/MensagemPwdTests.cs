using System.Linq;
using System.Text;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Protocolo;

namespace ChamadorPessoas.Core.Tests;

public class MensagemPwdTests
{
    private static Pessoa PessoaDe(string nome, TipoAtendimento tipo = TipoAtendimento.Normal)
    {
        return new Pessoa { Nome = nome, Tipo = tipo };
    }

    [Theory]
    [InlineData(TipoAtendimento.Normal)]
    [InlineData(TipoAtendimento.Preferencial)]
    public void Chamar_gera_pwd_spec_com_guiche_e_pessoa_para_os_dois_tipos(TipoAtendimento tipo)
    {
        Assert.Equal("pwd_spec;G1;Ana", MensagemPwd.Chamar(PessoaDe("Ana", tipo), "G1"));
    }

    [Fact]
    public void Rechamar_gera_pwd_reload_com_pessoa_e_guiche()
    {
        Assert.Equal("pwd_reload;Ana;G1", MensagemPwd.Rechamar(PessoaDe("Ana"), "G1"));
    }

    [Fact]
    public void Iniciar_gera_pwd_init_com_contadores_e_guiche()
    {
        Assert.Equal("pwd_init;5;3;G1", MensagemPwd.Iniciar("5", "3", "G1"));
    }

    [Fact]
    public void Resetar_gera_pwd_reset_sem_sufixo()
    {
        Assert.Equal("pwd_reset", MensagemPwd.Resetar());
    }

    [Fact]
    public void Atual_gera_pwd_current_com_valor()
    {
        Assert.Equal("pwd_current;Ana", MensagemPwd.Atual("Ana"));
    }

    [Fact]
    public void Inicial_gera_pwd_initial_com_contadores()
    {
        Assert.Equal("pwd_initial;5;3", MensagemPwd.Inicial("5", "3"));
    }

    [Fact]
    public void Chamar_troca_ponto_e_virgula_do_nome_por_espaco()
    {
        Assert.Equal("pwd_spec;G1;Ana Maria", MensagemPwd.Chamar(PessoaDe("Ana;Maria"), "G1"));
    }

    [Theory]
    [InlineData("Ana;Maria", "Ana Maria")]
    [InlineData("  Ana  ", "Ana")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void LimparCampo_remove_separador_e_espacos(string entrada, string esperado)
    {
        Assert.Equal(esperado, MensagemPwd.LimparCampo(entrada));
    }

    [Fact]
    public void ParaBytes_e_identico_a_utf16_le_sem_bom()
    {
        var texto = "pwd_spec;G1;Ana";

        var bytes = MensagemPwd.ParaBytes(texto);

        Assert.Equal(Encoding.Unicode.GetBytes(texto), bytes);
        Assert.False(bytes.Take(2).SequenceEqual(new byte[] { 0xFF, 0xFE }));
        Assert.Equal(texto.Length * 2, bytes.Length);
    }

    [Fact]
    public void ParaBytes_e_DeBytes_preservam_acentos()
    {
        var texto = "pwd_spec;Guichê 1;João Conceição";

        var bytes = MensagemPwd.ParaBytes(texto);

        Assert.Equal(texto, MensagemPwd.DeBytes(bytes, bytes.Length));
    }

    [Fact]
    public void DeBytes_ignora_terminador_nulo_do_buffer()
    {
        var bytes = MensagemPwd.ParaBytes("pwd_reset\0");

        Assert.Equal("pwd_reset", MensagemPwd.DeBytes(bytes, bytes.Length));
    }

    [Fact]
    public void TentarLerChamada_le_guiche_no_indice_1_e_valor_no_2()
    {
        var lido = MensagemPwd.TentarLerChamada("pwd_spec;G1;Ana", out var chamada);

        Assert.True(lido);
        Assert.Equal("Ana", chamada.Valor);
        Assert.Equal("G1", chamada.Guiche);
    }

    [Fact]
    public void TentarLerRechamada_le_valor_no_indice_1_e_guiche_no_2()
    {
        var lido = MensagemPwd.TentarLerRechamada("pwd_reload;Ana;G1", out var chamada);

        Assert.True(lido);
        Assert.Equal("Ana", chamada.Valor);
        Assert.Equal("G1", chamada.Guiche);
    }

    [Fact]
    public void TentarLerAtual_le_o_valor()
    {
        var lido = MensagemPwd.TentarLerAtual("pwd_current;Ana", out var atual);

        Assert.True(lido);
        Assert.Equal("Ana", atual.Valor);
        Assert.Equal(string.Empty, atual.Guiche);
    }

    [Theory]
    [InlineData("pwd_spec;G1", "", "G1")]
    [InlineData("pwd_spec", "", "")]
    public void TentarLerChamada_tolera_campos_faltando(string mensagem, string valor, string guiche)
    {
        var lido = MensagemPwd.TentarLerChamada(mensagem, out var chamada);

        Assert.True(lido);
        Assert.Equal(valor, chamada.Valor);
        Assert.Equal(guiche, chamada.Guiche);
    }

    [Theory]
    [InlineData("pwd_reload;Ana", "Ana", "")]
    [InlineData("pwd_reload", "", "")]
    public void TentarLerRechamada_tolera_campos_faltando(string mensagem, string valor, string guiche)
    {
        var lido = MensagemPwd.TentarLerRechamada(mensagem, out var chamada);

        Assert.True(lido);
        Assert.Equal(valor, chamada.Valor);
        Assert.Equal(guiche, chamada.Guiche);
    }

    [Fact]
    public void TentarLerAtual_tolera_campo_faltando()
    {
        var lido = MensagemPwd.TentarLerAtual("pwd_current", out var atual);

        Assert.True(lido);
        Assert.Equal(string.Empty, atual.Valor);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("pwd_next;G1")]
    [InlineData("pwd_reload;Ana;G1")]
    [InlineData("pwd_current;Ana")]
    public void TentarLerChamada_devolve_falso_para_vazio_e_outro_comando(string mensagem)
    {
        var lido = MensagemPwd.TentarLerChamada(mensagem, out var chamada);

        Assert.False(lido);
        Assert.Null(chamada);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("pwd_next;G1")]
    [InlineData("pwd_spec;G1;Ana")]
    public void TentarLerRechamada_devolve_falso_para_vazio_e_outro_comando(string mensagem)
    {
        Assert.False(MensagemPwd.TentarLerRechamada(mensagem, out var chamada));
        Assert.Null(chamada);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("pwd_next;G1")]
    [InlineData("pwd_spec;G1;Ana")]
    public void TentarLerAtual_devolve_falso_para_vazio_e_outro_comando(string mensagem)
    {
        Assert.False(MensagemPwd.TentarLerAtual(mensagem, out var atual));
        Assert.Null(atual);
    }

    [Fact]
    public void Confirmar_gera_pwd_ack_com_guiche_e_pessoa()
    {
        var chamada = new ChamadaAtual { Valor = "Ana", Guiche = "G1" };

        Assert.Equal("pwd_ack;G1;Ana", MensagemPwd.Confirmar(chamada));
    }

    [Fact]
    public void Confirmar_troca_ponto_e_virgula_do_nome_por_espaco()
    {
        var chamada = new ChamadaAtual { Valor = "Ana;Maria", Guiche = "G1" };

        Assert.Equal("pwd_ack;G1;Ana Maria", MensagemPwd.Confirmar(chamada));
    }

    [Fact]
    public void TentarLerConfirmacao_le_guiche_e_pessoa_na_ordem_do_ack()
    {
        var leu = MensagemPwd.TentarLerConfirmacao("pwd_ack;G1;Ana", out var chamada);

        Assert.True(leu);
        Assert.Equal("Ana", chamada.Valor);
        Assert.Equal("G1", chamada.Guiche);
    }

    [Theory]
    [InlineData("pwd_spec;G1;Ana")]
    [InlineData("pwd_reload;Ana;G1")]
    [InlineData("")]
    [InlineData(null)]
    public void TentarLerConfirmacao_recusa_o_que_nao_e_pwd_ack(string mensagem)
    {
        Assert.False(MensagemPwd.TentarLerConfirmacao(mensagem, out _));
    }

    [Theory]
    [InlineData(true, "pwd_audio;1")]
    [InlineData(false, "pwd_audio;0")]
    public void Audio_gera_pwd_audio_com_1_ou_0(bool vozLigada, string esperado)
    {
        Assert.Equal(esperado, MensagemPwd.Audio(vozLigada));
    }

    [Theory]
    [InlineData("pwd_audio;1", true, true)]
    [InlineData("pwd_audio;0", true, false)]
    [InlineData("pwd_audio;2", false, true)]
    [InlineData("pwd_audio", false, true)]
    [InlineData("pwd_spec;G1;Ana", false, true)]
    [InlineData("", false, true)]
    [InlineData(null, false, true)]
    public void TentarLerAudio_aceita_so_1_ou_0(string mensagem, bool lida, bool vozLigada)
    {
        bool voz;

        Assert.Equal(lida, MensagemPwd.TentarLerAudio(mensagem, out voz));
        Assert.Equal(vozLigada, voz);
    }
}
