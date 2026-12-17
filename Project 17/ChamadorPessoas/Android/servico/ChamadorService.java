package br.com.tvplayer.chamadorpessoas.guiche.servico;

import br.com.tvplayer.chamadorpessoas.guiche.dados.Repositorio;
import br.com.tvplayer.chamadorpessoas.guiche.modelo.ConfiguracaoRotulo;
import br.com.tvplayer.chamadorpessoas.guiche.modelo.FilaGuiche;
import br.com.tvplayer.chamadorpessoas.guiche.modelo.Pessoa;
import br.com.tvplayer.chamadorpessoas.guiche.modelo.TipoAtendimento;
import br.com.tvplayer.chamadorpessoas.guiche.protocolo.CampoPwd;
import br.com.tvplayer.chamadorpessoas.guiche.protocolo.MontadorPwd;
import br.com.tvplayer.chamadorpessoas.guiche.rede.EnviadorMensagem;
import br.com.tvplayer.chamadorpessoas.guiche.validacao.ValidadorNomeGuiche;

import java.io.IOException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Date;
import java.util.List;

public final class ChamadorService
{
    private final Repositorio<FilaGuiche> repositorio;
    private final EnviadorMensagem enviador;
    private final Relogio relogio;
    private final FilaGuiche fila;
    private volatile String guiche;
    private volatile boolean vozDoPainelLigada = true;
    private volatile boolean sinalDoPainelLigado = true;
    private volatile String rotuloDoPainel = ConfiguracaoRotulo.PADRAO;

    public ChamadorService(Repositorio<FilaGuiche> repositorio, EnviadorMensagem enviador, String guiche, Relogio relogio)
        throws FilaIlegivelException
    {
        if (repositorio == null || enviador == null || guiche == null || relogio == null)
        {
            throw new IllegalArgumentException("argumento obrigatorio ausente");
        }

        this.repositorio = repositorio;
        this.enviador = enviador;
        this.guiche = guiche;
        this.relogio = relogio;
        this.fila = carregarFila();
    }

    public String getGuiche()
    {
        return guiche;
    }

    public void renomearGuiche(String novoNome)
    {
        if (!ValidadorNomeGuiche.ehValido(novoNome))
        {
            throw new IllegalArgumentException(ValidadorNomeGuiche.NOME_GUICHE_INVALIDO);
        }

        guiche = CampoPwd.aparar(novoNome);
    }

    public boolean isVozDoPainelLigada()
    {
        return vozDoPainelLigada;
    }

    public void setVozDoPainelLigada(boolean ligada)
    {
        vozDoPainelLigada = ligada;
    }

    public boolean isSinalDoPainelLigado()
    {
        return sinalDoPainelLigado;
    }

    public void setSinalDoPainelLigado(boolean ligado)
    {
        sinalDoPainelLigado = ligado;
    }

    public String getRotuloDoPainel()
    {
        return rotuloDoPainel;
    }

    public void setRotuloDoPainel(String rotulo)
    {
        rotuloDoPainel = rotulo;
    }

    public List<Pessoa> getAguardando()
    {
        return Collections.unmodifiableList(new ArrayList<Pessoa>(fila.getAguardando()));
    }

    public Pessoa getEmAtendimento()
    {
        return fila.getEmAtendimento();
    }

    public Pessoa cadastrar(String nome, TipoAtendimento tipo) throws IOException
    {
        if (nome == null || CampoPwd.aparar(nome).isEmpty())
        {
            throw new IllegalArgumentException("O nome da pessoa e obrigatorio.");
        }

        Pessoa pessoa = new Pessoa(CampoPwd.aparar(nome), tipo, new Date(relogio.agoraEmMilissegundos()));
        fila.getAguardando().add(pessoa);
        repositorio.salvar(fila);
        return pessoa;
    }

    public Pessoa chamar(TipoAtendimento tipo) throws IOException
    {
        Pessoa pessoa = primeiraDoTipo(tipo);
        if (pessoa == null)
        {
            return null;
        }

        fila.getAguardando().remove(pessoa);
        fila.setEmAtendimento(pessoa);
        repositorio.salvar(fila);
        enviarAjustesDoPainel();
        enviador.enviar(MontadorPwd.chamar(pessoa, guiche));
        return pessoa;
    }

    public Pessoa rechamar() throws IOException
    {
        Pessoa pessoa = fila.getEmAtendimento();
        if (pessoa == null)
        {
            return null;
        }

        enviarAjustesDoPainel();
        enviador.enviar(MontadorPwd.rechamar(pessoa, guiche));
        return pessoa;
    }

    public void remover(Pessoa pessoa) throws IOException
    {
        fila.getAguardando().remove(pessoa);
        repositorio.salvar(fila);
    }

    public void moverNoTipo(Pessoa pessoa, int novaPosicao) throws IOException
    {
        List<Pessoa> mesmoTipo = aguardandoDoTipo(pessoa.getTipo());
        int posicaoAtual = mesmoTipo.indexOf(pessoa);
        int destino = Math.max(0, Math.min(novaPosicao, mesmoTipo.size() - 1));
        if (posicaoAtual < 0 || destino == posicaoAtual)
        {
            return;
        }

        mesmoTipo.remove(posicaoAtual);
        mesmoTipo.add(destino, pessoa);

        int proxima = 0;
        List<Pessoa> aguardando = fila.getAguardando();
        for (int indice = 0; indice < aguardando.size(); indice++)
        {
            if (aguardando.get(indice).getTipo() == pessoa.getTipo())
            {
                aguardando.set(indice, mesmoTipo.get(proxima++));
            }
        }

        repositorio.salvar(fila);
    }

    public void limparFila() throws IOException
    {
        fila.getAguardando().clear();
        fila.setEmAtendimento(null);
        repositorio.salvar(fila);
    }

    private Pessoa primeiraDoTipo(TipoAtendimento tipo)
    {
        for (Pessoa pessoa : fila.getAguardando())
        {
            if (pessoa.getTipo() == tipo)
            {
                return pessoa;
            }
        }

        return null;
    }

    private List<Pessoa> aguardandoDoTipo(TipoAtendimento tipo)
    {
        List<Pessoa> doTipo = new ArrayList<Pessoa>();
        for (Pessoa pessoa : fila.getAguardando())
        {
            if (pessoa.getTipo() == tipo)
            {
                doTipo.add(pessoa);
            }
        }

        return doTipo;
    }

    private void enviarAjustesDoPainel() throws IOException
    {
        enviador.enviar(MontadorPwd.rotulo(rotuloDoPainel));
        enviador.enviar(MontadorPwd.audio(vozDoPainelLigada));
        enviador.enviar(MontadorPwd.sinal(sinalDoPainelLigado));
    }

    private FilaGuiche carregarFila() throws FilaIlegivelException
    {
        try
        {
            return repositorio.carregar();
        }
        catch (Exception erro)
        {
            throw new FilaIlegivelException(erro);
        }
    }
}
