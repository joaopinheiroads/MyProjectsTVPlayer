package br.com.tvplayer.chamadorpessoas.guiche.protocolo;

public final class ComandoPwd
{
    public static final String CHAMAR_ESPECIFICA = "pwd_spec";
    public static final String RECHAMAR = "pwd_reload";
    public static final String CONFIRMAR = "pwd_ack";
    public static final String AUDIO = "pwd_audio";
    public static final String SINAL = "pwd_sinal";
    public static final String ROTULO = "pwd_rotulo";
    public static final String LIGADO = "1";
    public static final String DESLIGADO = "0";
    public static final char SEPARADOR = ';';

    private ComandoPwd()
    {
    }
}
