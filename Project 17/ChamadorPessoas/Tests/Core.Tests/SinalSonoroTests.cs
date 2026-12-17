using System;
using System.Text;
using ChamadorPessoas.Core.Audio;

namespace ChamadorPessoas.Core.Tests;

public class SinalSonoroTests
{
    private readonly byte[] _wav = SinalSonoro.GerarWav();

    private short Amostra(int indice)
    {
        return BitConverter.ToInt16(_wav, SinalSonoro.TAMANHO_DO_CABECALHO + indice * 2);
    }

    private int TotalDeAmostras()
    {
        return (_wav.Length - SinalSonoro.TAMANHO_DO_CABECALHO) / 2;
    }

    private int CruzamentosPorZero(int primeira, int quantidade)
    {
        var cruzamentos = 0;
        short anterior = 0;
        for (var i = primeira; i < primeira + quantidade; i++)
        {
            var atual = Amostra(i);
            if (atual == 0)
            {
                continue;
            }

            if (anterior != 0 && Math.Sign(atual) != Math.Sign(anterior))
            {
                cruzamentos++;
            }

            anterior = atual;
        }

        return cruzamentos;
    }

    [Fact]
    public void Cabecalho_e_um_WAV_PCM_mono_de_16_bits_a_44100_Hz()
    {
        Assert.Equal("RIFF", Encoding.ASCII.GetString(_wav, 0, 4));
        Assert.Equal("WAVE", Encoding.ASCII.GetString(_wav, 8, 4));
        Assert.Equal("fmt ", Encoding.ASCII.GetString(_wav, 12, 4));
        Assert.Equal(16, BitConverter.ToInt32(_wav, 16));
        Assert.Equal(1, BitConverter.ToInt16(_wav, 20));
        Assert.Equal(1, BitConverter.ToInt16(_wav, 22));
        Assert.Equal(44100, BitConverter.ToInt32(_wav, 24));
        Assert.Equal(88200, BitConverter.ToInt32(_wav, 28));
        Assert.Equal(2, BitConverter.ToInt16(_wav, 32));
        Assert.Equal(16, BitConverter.ToInt16(_wav, 34));
        Assert.Equal("data", Encoding.ASCII.GetString(_wav, 36, 4));
    }

    [Fact]
    public void Tamanhos_do_cabecalho_batem_com_o_tamanho_real_do_arquivo()
    {
        var dados = _wav.Length - SinalSonoro.TAMANHO_DO_CABECALHO;

        Assert.Equal(dados, BitConverter.ToInt32(_wav, 40));
        Assert.Equal(_wav.Length - 8, BitConverter.ToInt32(_wav, 4));
    }

    [Fact]
    public void Duracao_declarada_bate_com_o_numero_de_amostras()
    {
        var segundos = (double)TotalDeAmostras() / SinalSonoro.TAXA_DE_AMOSTRAGEM;

        Assert.Equal(0.6, segundos, 3);
        Assert.Equal(TimeSpan.FromMilliseconds(600), SinalSonoro.Duracao);
    }

    [Fact]
    public void Comeca_e_termina_em_silencio_para_nao_estalar()
    {
        Assert.Equal(0, Amostra(0));
        Assert.True(Math.Abs((int)Amostra(TotalDeAmostras() - 1)) < 50);
    }

    [Fact]
    public void Volume_nunca_passa_do_limite_configurado()
    {
        var limite = SinalSonoro.VOLUME * short.MaxValue;
        var maior = 0;
        for (var i = 0; i < TotalDeAmostras(); i++)
        {
            maior = Math.Max(maior, Math.Abs((int)Amostra(i)));
        }

        Assert.True(maior > limite * 0.5);
        Assert.True(maior <= limite);
    }

    [Fact]
    public void Tem_dois_tons_o_primeiro_mais_agudo_que_o_segundo()
    {
        var porTom = SinalSonoro.AmostrasPorTom;
        var primeiro = CruzamentosPorZero(0, porTom);
        var segundo = CruzamentosPorZero(porTom, porTom);

        var esperadoPrimeiro = 2 * SinalSonoro.PRIMEIRO_TOM_HZ * SinalSonoro.DURACAO_DE_CADA_TOM_MS / 1000;
        var esperadoSegundo = 2 * SinalSonoro.SEGUNDO_TOM_HZ * SinalSonoro.DURACAO_DE_CADA_TOM_MS / 1000;
        Assert.InRange(primeiro, esperadoPrimeiro * 0.92, esperadoPrimeiro * 1.08);
        Assert.InRange(segundo, esperadoSegundo * 0.92, esperadoSegundo * 1.08);
        Assert.True(primeiro > segundo);
    }

    [Fact]
    public void Gerar_duas_vezes_devolve_os_mesmos_bytes()
    {
        Assert.Equal(_wav, SinalSonoro.GerarWav());
    }
}
