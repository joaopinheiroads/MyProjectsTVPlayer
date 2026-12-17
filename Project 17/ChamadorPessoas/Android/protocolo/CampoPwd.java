package br.com.tvplayer.chamadorpessoas.guiche.protocolo;

import java.util.regex.Pattern;

public final class CampoPwd
{
    private static final String ESPACOS_DO_DOTNET =
        "\t\n\u000B\f\r \u0085                 　";

    private static final Pattern SEPARADOR = Pattern.compile(Pattern.quote(String.valueOf(ComandoPwd.SEPARADOR)));

    private CampoPwd()
    {
    }

    public static String limpar(String valor)
    {
        if (valor == null || aparar(valor).isEmpty())
        {
            return "";
        }

        return aparar(valor.replace(ComandoPwd.SEPARADOR, ' '));
    }

    public static String[] separar(String mensagem)
    {
        return SEPARADOR.split(mensagem, -1);
    }

    public static String campoOuVazio(String[] campos, int indice)
    {
        return indice >= 0 && indice < campos.length ? campos[indice] : "";
    }

    public static String aparar(String texto)
    {
        int inicio = 0;
        int fim = texto.length();

        while (inicio < fim && ehEspaco(texto.charAt(inicio)))
        {
            inicio++;
        }

        while (fim > inicio && ehEspaco(texto.charAt(fim - 1)))
        {
            fim--;
        }

        return texto.substring(inicio, fim);
    }

    public static boolean ehEspaco(char letra)
    {
        return ESPACOS_DO_DOTNET.indexOf(letra) >= 0;
    }
}
