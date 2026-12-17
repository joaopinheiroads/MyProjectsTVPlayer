using System;
using System.IO;
using System.Text;

namespace ChamadorPessoas.Core.Audio
{
    public static class SinalSonoro
    {
        public const int TAXA_DE_AMOSTRAGEM = 44100;
        public const short CANAIS = 1;
        public const short BITS_POR_AMOSTRA = 16;
        public const double PRIMEIRO_TOM_HZ = 660.0;
        public const double SEGUNDO_TOM_HZ = 523.25;
        public const int DURACAO_DE_CADA_TOM_MS = 300;
        public const int ATAQUE_MS = 10;
        public const double VOLUME = 0.6;
        public const int TAMANHO_DO_CABECALHO = 44;

        private const int TONS = 2;
        private const int MILISSEGUNDOS_POR_SEGUNDO = 1000;
        private const int BYTES_POR_AMOSTRA = BITS_POR_AMOSTRA / 8;
        private const int FORMATO_PCM = 1;
        private const int TAMANHO_DO_BLOCO_FMT = 16;

        public static TimeSpan Duracao
        {
            get { return TimeSpan.FromMilliseconds(DURACAO_DE_CADA_TOM_MS * TONS); }
        }

        public static int AmostrasPorTom
        {
            get { return TAXA_DE_AMOSTRAGEM * DURACAO_DE_CADA_TOM_MS / MILISSEGUNDOS_POR_SEGUNDO; }
        }

        public static byte[] GerarWav()
        {
            var dados = GerarAmostras();
            using (var memoria = new MemoryStream())
            using (var escritor = new BinaryWriter(memoria))
            {
                EscreverCabecalho(escritor, dados.Length);
                escritor.Write(dados);
                escritor.Flush();
                return memoria.ToArray();
            }
        }

        private static byte[] GerarAmostras()
        {
            var porTom = AmostrasPorTom;
            var dados = new byte[porTom * TONS * BYTES_POR_AMOSTRA];
            Preencher(dados, 0, PRIMEIRO_TOM_HZ, porTom);
            Preencher(dados, porTom, SEGUNDO_TOM_HZ, porTom);
            return dados;
        }

        private static void Preencher(byte[] dados, int primeiraAmostra, double frequencia, int quantidade)
        {
            var amostrasDeAtaque = TAXA_DE_AMOSTRAGEM * ATAQUE_MS / MILISSEGUNDOS_POR_SEGUNDO;
            for (var i = 0; i < quantidade; i++)
            {
                var segundos = (double)i / TAXA_DE_AMOSTRAGEM;
                var ataque = Math.Min(1.0, (double)i / amostrasDeAtaque);
                var queda = 1.0 - (double)i / quantidade;
                var valor = Math.Sin(2 * Math.PI * frequencia * segundos) * ataque * queda * VOLUME;
                var amostra = (short)Math.Round(valor * short.MaxValue);
                var posicao = (primeiraAmostra + i) * BYTES_POR_AMOSTRA;
                dados[posicao] = (byte)(amostra & 0xFF);
                dados[posicao + 1] = (byte)((amostra >> 8) & 0xFF);
            }
        }

        private static void EscreverCabecalho(BinaryWriter escritor, int tamanhoDosDados)
        {
            var bytesPorSegundo = TAXA_DE_AMOSTRAGEM * CANAIS * BYTES_POR_AMOSTRA;
            var alinhamento = (short)(CANAIS * BYTES_POR_AMOSTRA);

            escritor.Write(Encoding.ASCII.GetBytes("RIFF"));
            escritor.Write(TAMANHO_DO_CABECALHO - 8 + tamanhoDosDados);
            escritor.Write(Encoding.ASCII.GetBytes("WAVE"));
            escritor.Write(Encoding.ASCII.GetBytes("fmt "));
            escritor.Write(TAMANHO_DO_BLOCO_FMT);
            escritor.Write((short)FORMATO_PCM);
            escritor.Write(CANAIS);
            escritor.Write(TAXA_DE_AMOSTRAGEM);
            escritor.Write(bytesPorSegundo);
            escritor.Write(alinhamento);
            escritor.Write(BITS_POR_AMOSTRA);
            escritor.Write(Encoding.ASCII.GetBytes("data"));
            escritor.Write(tamanhoDosDados);
        }
    }
}
