package br.com.tvplayer.chamadorpessoas.guiche.protocolo;

import java.nio.charset.Charset;

public final class CodificacaoPwd
{
    private static final Charset UTF16_LE_SEM_BOM = Charset.forName("UTF-16LE");
    private static final char TERMINADOR_NULO = '\0';

    private CodificacaoPwd()
    {
    }

    public static byte[] paraBytes(String mensagem)
    {
        return mensagem.getBytes(UTF16_LE_SEM_BOM);
    }

    public static String deBytes(byte[] dados, int tamanho)
    {
        String texto = new String(dados, 0, tamanho, UTF16_LE_SEM_BOM);
        int fim = texto.length();

        while (fim > 0 && texto.charAt(fim - 1) == TERMINADOR_NULO)
        {
            fim--;
        }

        return texto.substring(0, fim);
    }
}
