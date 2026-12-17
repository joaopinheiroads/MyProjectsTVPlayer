using System.Text;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Core.Protocolo;

public static class MensagemPwd
{
    public const string CHAMAR_ESPECIFICA = "pwd_spec";
    public const string RECHAMAR = "pwd_reload";
    public const string INICIAR = "pwd_init";
    public const string RESETAR = "pwd_reset";
    public const string ATUAL = "pwd_current";
    public const string INICIAL = "pwd_initial";
    public const string CONFIRMAR = "pwd_ack";
    public const string AUDIO = "pwd_audio";
    public const string SINAL = "pwd_sinal";
    public const string ROTULO = "pwd_rotulo";
    public const string VOZ_LIGADA = "1";
    public const string VOZ_DESLIGADA = "0";
    public const string SINAL_LIGADO = "1";
    public const string SINAL_DESLIGADO = "0";
    public const char SEPARADOR = ';';

    public static readonly Encoding Codificacao = Encoding.Unicode;

    public static string Chamar(Pessoa pessoa, string guiche)
    {
        return Montar(CHAMAR_ESPECIFICA, guiche, pessoa.Nome);
    }

    public static string Rechamar(Pessoa pessoa, string guiche)
    {
        return Montar(RECHAMAR, pessoa.Nome, guiche);
    }

    public static string Iniciar(string normal, string preferencial, string guiche)
    {
        return Montar(INICIAR, normal, preferencial, guiche);
    }

    public static string Resetar()
    {
        return RESETAR;
    }

    public static string Atual(string valor)
    {
        return Montar(ATUAL, valor);
    }

    public static string Inicial(string normal, string preferencial)
    {
        return Montar(INICIAL, normal, preferencial);
    }

    public static string Confirmar(ChamadaAtual chamada)
    {
        return Montar(CONFIRMAR, chamada.Guiche, chamada.Valor);
    }

    public static string Audio(bool vozLigada)
    {
        return Montar(AUDIO, vozLigada ? VOZ_LIGADA : VOZ_DESLIGADA);
    }

    public static string Sinal(bool sinalLigado)
    {
        return Montar(SINAL, sinalLigado ? SINAL_LIGADO : SINAL_DESLIGADO);
    }

    public static string Rotulo(string rotulo)
    {
        return Montar(ROTULO, rotulo);
    }

    public static byte[] ParaBytes(string mensagem)
    {
        return Codificacao.GetBytes(mensagem);
    }

    public static string DeBytes(byte[] dados, int tamanho)
    {
        return Codificacao.GetString(dados, 0, tamanho).TrimEnd('\0');
    }

    public static bool TentarLerChamada(string mensagem, out ChamadaAtual chamada)
    {
        return TentarLer(mensagem, CHAMAR_ESPECIFICA, 2, 1, out chamada);
    }

    public static bool TentarLerRechamada(string mensagem, out ChamadaAtual chamada)
    {
        return TentarLer(mensagem, RECHAMAR, 1, 2, out chamada);
    }

    public static bool TentarLerConfirmacao(string mensagem, out ChamadaAtual chamada)
    {
        return TentarLer(mensagem, CONFIRMAR, 2, 1, out chamada);
    }

    public static bool TentarLerAudio(string mensagem, out bool vozLigada)
    {
        return TentarLerLigado(mensagem, AUDIO, out vozLigada);
    }

    public static bool TentarLerSinal(string mensagem, out bool sinalLigado)
    {
        return TentarLerLigado(mensagem, SINAL, out sinalLigado);
    }

    public static bool TentarLerRotulo(string mensagem, out string rotulo)
    {
        rotulo = string.Empty;
        if (string.IsNullOrEmpty(mensagem))
        {
            return false;
        }

        var campos = mensagem.Split(SEPARADOR);
        if (campos[0] != ROTULO)
        {
            return false;
        }

        rotulo = CampoOuVazio(campos, 1);
        return true;
    }

    public static bool TentarLerAtual(string mensagem, out ChamadaAtual atual)
    {
        return TentarLer(mensagem, ATUAL, 1, -1, out atual);
    }

    public static string LimparCampo(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return string.Empty;
        }

        return valor.Replace(SEPARADOR, ' ').Trim();
    }

    private static bool TentarLerLigado(string mensagem, string comando, out bool ligado)
    {
        ligado = true;
        if (string.IsNullOrEmpty(mensagem))
        {
            return false;
        }

        var campos = mensagem.Split(SEPARADOR);
        if (campos[0] != comando)
        {
            return false;
        }

        var valor = CampoOuVazio(campos, 1);
        if (valor != VOZ_LIGADA && valor != VOZ_DESLIGADA)
        {
            return false;
        }

        ligado = valor == VOZ_LIGADA;
        return true;
    }

    private static bool TentarLer(string mensagem, string comando, int indiceValor, int indiceGuiche, out ChamadaAtual chamada)
    {
        chamada = null;
        if (string.IsNullOrEmpty(mensagem))
        {
            return false;
        }

        var campos = mensagem.Split(SEPARADOR);
        if (campos[0] != comando)
        {
            return false;
        }

        chamada = new ChamadaAtual
        {
            Valor = CampoOuVazio(campos, indiceValor),
            Guiche = CampoOuVazio(campos, indiceGuiche)
        };
        return true;
    }

    private static string Montar(string comando, params string[] campos)
    {
        var limpos = new string[campos.Length + 1];
        limpos[0] = comando;
        for (var i = 0; i < campos.Length; i++)
        {
            limpos[i + 1] = LimparCampo(campos[i]);
        }

        return string.Join(SEPARADOR.ToString(), limpos);
    }

    private static string CampoOuVazio(string[] campos, int indice)
    {
        return indice >= 0 && indice < campos.Length ? campos[indice] : string.Empty;
    }
}
