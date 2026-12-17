package br.com.tvplayer.chamadorpessoas.guiche.protocolo;

import br.com.tvplayer.chamadorpessoas.guiche.modelo.ChamadaAtual;

public final class LeitorPwd
{
    private LeitorPwd()
    {
    }

    public static ChamadaAtual lerChamada(String mensagem)
    {
        return lerChamadaDe(mensagem, ComandoPwd.CHAMAR_ESPECIFICA, 2, 1);
    }

    public static ChamadaAtual lerRechamada(String mensagem)
    {
        return lerChamadaDe(mensagem, ComandoPwd.RECHAMAR, 1, 2);
    }

    public static ChamadaAtual lerConfirmacao(String mensagem)
    {
        return lerChamadaDe(mensagem, ComandoPwd.CONFIRMAR, 2, 1);
    }

    public static Boolean lerAudio(String mensagem)
    {
        return lerLigado(mensagem, ComandoPwd.AUDIO);
    }

    public static Boolean lerSinal(String mensagem)
    {
        return lerLigado(mensagem, ComandoPwd.SINAL);
    }

    public static String lerRotulo(String mensagem)
    {
        String[] campos = camposDoComando(mensagem, ComandoPwd.ROTULO);
        return campos == null ? null : CampoPwd.campoOuVazio(campos, 1);
    }

    private static Boolean lerLigado(String mensagem, String comando)
    {
        String[] campos = camposDoComando(mensagem, comando);
        if (campos == null)
        {
            return null;
        }

        String valor = CampoPwd.campoOuVazio(campos, 1);
        if (!valor.equals(ComandoPwd.LIGADO) && !valor.equals(ComandoPwd.DESLIGADO))
        {
            return null;
        }

        return valor.equals(ComandoPwd.LIGADO);
    }

    private static ChamadaAtual lerChamadaDe(String mensagem, String comando, int indiceValor, int indiceGuiche)
    {
        String[] campos = camposDoComando(mensagem, comando);
        if (campos == null)
        {
            return null;
        }

        return new ChamadaAtual(CampoPwd.campoOuVazio(campos, indiceValor), CampoPwd.campoOuVazio(campos, indiceGuiche));
    }

    private static String[] camposDoComando(String mensagem, String comando)
    {
        if (mensagem == null || mensagem.isEmpty())
        {
            return null;
        }

        String[] campos = CampoPwd.separar(mensagem);
        return campos[0].equals(comando) ? campos : null;
    }
}
