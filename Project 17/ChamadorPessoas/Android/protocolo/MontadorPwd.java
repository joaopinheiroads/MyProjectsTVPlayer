package br.com.tvplayer.chamadorpessoas.guiche.protocolo;

import br.com.tvplayer.chamadorpessoas.guiche.modelo.ChamadaAtual;
import br.com.tvplayer.chamadorpessoas.guiche.modelo.Pessoa;

public final class MontadorPwd
{
    private MontadorPwd()
    {
    }

    public static String chamar(Pessoa pessoa, String guiche)
    {
        return montar(ComandoPwd.CHAMAR_ESPECIFICA, guiche, pessoa.getNome());
    }

    public static String rechamar(Pessoa pessoa, String guiche)
    {
        return montar(ComandoPwd.RECHAMAR, pessoa.getNome(), guiche);
    }

    public static String confirmar(ChamadaAtual chamada)
    {
        return montar(ComandoPwd.CONFIRMAR, chamada.getGuiche(), chamada.getValor());
    }

    public static String audio(boolean vozLigada)
    {
        return montar(ComandoPwd.AUDIO, ligadoOuDesligado(vozLigada));
    }

    public static String sinal(boolean sinalLigado)
    {
        return montar(ComandoPwd.SINAL, ligadoOuDesligado(sinalLigado));
    }

    public static String rotulo(String rotulo)
    {
        return montar(ComandoPwd.ROTULO, rotulo);
    }

    private static String ligadoOuDesligado(boolean ligado)
    {
        return ligado ? ComandoPwd.LIGADO : ComandoPwd.DESLIGADO;
    }

    private static String montar(String comando, String... campos)
    {
        StringBuilder mensagem = new StringBuilder(comando);

        for (String campo : campos)
        {
            mensagem.append(ComandoPwd.SEPARADOR).append(CampoPwd.limpar(campo));
        }

        return mensagem.toString();
    }
}
