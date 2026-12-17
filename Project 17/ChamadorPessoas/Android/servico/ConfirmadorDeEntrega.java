package br.com.tvplayer.chamadorpessoas.guiche.servico;

import br.com.tvplayer.chamadorpessoas.guiche.modelo.ChamadaAtual;
import br.com.tvplayer.chamadorpessoas.guiche.modelo.ResultadoEntrega;
import br.com.tvplayer.chamadorpessoas.guiche.protocolo.ComandoPwd;
import br.com.tvplayer.chamadorpessoas.guiche.protocolo.LeitorPwd;
import br.com.tvplayer.chamadorpessoas.guiche.rede.EnviadorDireto;
import br.com.tvplayer.chamadorpessoas.guiche.rede.EnviadorMensagem;
import br.com.tvplayer.chamadorpessoas.guiche.rede.OuvinteDeMensagem;

import java.io.IOException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;

public final class ConfirmadorDeEntrega implements VerificadorDeEntrega, OuvinteDeMensagem
{
    public static final long ESPERA_PADRAO_MS = 1500;
    public static final long VALIDADE_DO_PAINEL_MS = 10L * 60 * 1000;
    public static final long TOLERANCIA_DE_INICIO_MS = 1000;
    public static final long RETENCAO_DA_CONFIRMACAO_MS = 60L * 1000;

    private final EnviadorMensagem enviador;
    private final EnviadorDireto direto;
    private final Espera espera;
    private final Relogio relogio;
    private final long tempoDeEsperaMs;
    private final int quantidadeDePaineis;
    private final Object trava = new Object();
    private final Map<String, Long> paineisVistos = new HashMap<String, Long>();
    private final List<Confirmacao> confirmacoes = new ArrayList<Confirmacao>();

    public ConfirmadorDeEntrega(EnviadorMensagem enviador, EnviadorDireto direto, Espera espera, Relogio relogio, int quantidadeDePaineis)
    {
        this(enviador, direto, espera, relogio, ESPERA_PADRAO_MS, quantidadeDePaineis);
    }

    public ConfirmadorDeEntrega(EnviadorMensagem enviador, EnviadorDireto direto, Espera espera, Relogio relogio, long tempoDeEsperaMs, int quantidadeDePaineis)
    {
        if (enviador == null || direto == null || espera == null || relogio == null)
        {
            throw new IllegalArgumentException("argumento obrigatorio ausente");
        }

        this.enviador = enviador;
        this.direto = direto;
        this.espera = espera;
        this.relogio = relogio;
        this.tempoDeEsperaMs = tempoDeEsperaMs;
        this.quantidadeDePaineis = quantidadeDePaineis;
    }

    @Override
    public void aoReceberMensagem(String texto, String origem)
    {
        registrar(texto, origem);
    }

    public void registrar(String mensagem, String origem)
    {
        ChamadaAtual chamada = LeitorPwd.lerConfirmacao(mensagem);
        if (chamada == null)
        {
            return;
        }

        long agora = relogio.agoraEmMilissegundos();
        synchronized (trava)
        {
            paineisVistos.put(origem, agora);
            descartarConfirmacoesAntigas(agora);
            confirmacoes.add(new Confirmacao(chave(chamada), origem, agora));
        }
    }

    @Override
    public ResultadoEntrega acompanhar(String mensagem) throws IOException, InterruptedException
    {
        ChamadaAtual chamada = LeitorPwd.lerChamada(mensagem);
        if (chamada == null)
        {
            return ResultadoEntrega.NAO_VERIFICADA;
        }

        String chave = chave(chamada);
        long inicio = relogio.agoraEmMilissegundos() - TOLERANCIA_DE_INICIO_MS;
        List<String> esperados = paineisEsperados();

        espera.aguardar(tempoDeEsperaMs);
        Set<String> confirmados = confirmados(chave, inicio);
        if (!reenviar(mensagem, esperados, confirmados))
        {
            return resultado(esperados, confirmados);
        }

        espera.aguardar(tempoDeEsperaMs);
        return resultado(esperados, confirmados(chave, inicio));
    }

    private void descartarConfirmacoesAntigas(long agora)
    {
        Iterator<Confirmacao> iterador = confirmacoes.iterator();
        while (iterador.hasNext())
        {
            if (agora - iterador.next().em > RETENCAO_DA_CONFIRMACAO_MS)
            {
                iterador.remove();
            }
        }
    }

    private boolean reenviar(String mensagem, List<String> esperados, Set<String> confirmados) throws IOException
    {
        List<String> faltantes = faltantes(esperados, confirmados);
        if (faltantes.isEmpty() && confirmados.size() >= quantidadeDePaineis)
        {
            return false;
        }

        if (totalConhecido(esperados, confirmados) < quantidadeDePaineis)
        {
            enviador.enviar(mensagem);
            return true;
        }

        for (String endereco : faltantes)
        {
            direto.enviarPara(endereco, mensagem);
        }

        return !faltantes.isEmpty();
    }

    private ResultadoEntrega resultado(List<String> esperados, Set<String> confirmados)
    {
        if (confirmados.isEmpty())
        {
            return ResultadoEntrega.SEM_RESPOSTA;
        }

        int total = Math.max(quantidadeDePaineis, totalConhecido(esperados, confirmados));
        if (confirmados.size() >= total)
        {
            return ResultadoEntrega.confirmada(confirmados.size());
        }

        return ResultadoEntrega.parcial(confirmados.size(), total, faltantes(esperados, confirmados));
    }

    private static int totalConhecido(List<String> esperados, Set<String> confirmados)
    {
        Set<String> uniao = new HashSet<String>(esperados);
        uniao.addAll(confirmados);
        return uniao.size();
    }

    private static List<String> faltantes(List<String> esperados, Set<String> confirmados)
    {
        List<String> faltantes = new ArrayList<String>();
        for (String endereco : esperados)
        {
            if (!confirmados.contains(endereco))
            {
                faltantes.add(endereco);
            }
        }

        return faltantes;
    }

    private List<String> paineisEsperados()
    {
        long agora = relogio.agoraEmMilissegundos();
        List<String> esperados = new ArrayList<String>();
        synchronized (trava)
        {
            for (Map.Entry<String, Long> visto : paineisVistos.entrySet())
            {
                if (agora - visto.getValue() <= VALIDADE_DO_PAINEL_MS)
                {
                    esperados.add(visto.getKey());
                }
            }
        }

        Collections.sort(esperados);
        return esperados;
    }

    private Set<String> confirmados(String chave, long desde)
    {
        Set<String> enderecos = new HashSet<String>();
        synchronized (trava)
        {
            for (Confirmacao confirmacao : confirmacoes)
            {
                if (confirmacao.chave.equals(chave) && confirmacao.em >= desde)
                {
                    enderecos.add(confirmacao.origem);
                }
            }
        }

        return enderecos;
    }

    private static String chave(ChamadaAtual chamada)
    {
        return chamada.getGuiche() + ComandoPwd.SEPARADOR + chamada.getValor();
    }

    private static final class Confirmacao
    {
        private final String chave;
        private final String origem;
        private final long em;

        private Confirmacao(String chave, String origem, long em)
        {
            this.chave = chave;
            this.origem = origem;
            this.em = em;
        }
    }
}
