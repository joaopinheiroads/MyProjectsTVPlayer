using System;
using System.Globalization;
using System.Linq;
using System.Speech.Synthesis;
using System.Threading;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Audio;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Painel.Aviso
{
    public class AvisoFalado : IAvisoSonoro, IDisposable
    {
        private const string CULTURA_DA_VOZ = "pt-BR";
        private const string MODELO_DA_FALA = "{0}, {1} {2}";

        private readonly SpeechSynthesizer _sintetizador;
        private readonly ReprodutorDoSinal _sinal = new ReprodutorDoSinal(SinalSonoro.GerarWav());
        private int _anuncioAtual;

        public AvisoFalado()
        {
            _sintetizador = CriarSintetizadorEmPortugues();
        }

        public event Action<string> FalhaNaVoz;

        public bool VozLigada { get; set; } = true;

        public bool SinalLigado { get; set; } = true;

        public string Rotulo { get; set; } = ConfiguracaoRotulo.PADRAO;

        public bool VozDisponivel
        {
            get { return _sintetizador != null; }
        }

        public void Anunciar(string nome, string guiche)
        {
            var anuncio = Interlocked.Increment(ref _anuncioAtual);
            var sinalLigado = SinalLigado;
            if (!VozLigada)
            {
                TocarSoOSinal(sinalLigado);
                return;
            }

            var frase = string.Format(MODELO_DA_FALA, nome, Rotulo, guiche);
            Task.Run(() => TocarSinalEFalar(anuncio, frase, sinalLigado));
        }

        public void Dispose()
        {
            _sinal.Dispose();
            if (_sintetizador != null)
            {
                _sintetizador.Dispose();
            }
        }

        private void TocarSoOSinal(bool sinalLigado)
        {
            if (sinalLigado)
            {
                _sinal.Tocar();
            }
        }

        private void TocarSinalEFalar(int anuncio, string frase, bool sinalLigado)
        {
            if (sinalLigado)
            {
                _sinal.TocarAteOFim();
            }

            if (anuncio == Volatile.Read(ref _anuncioAtual))
            {
                Falar(frase);
            }
        }

        private void Falar(string frase)
        {
            if (_sintetizador == null)
            {
                return;
            }

            try
            {
                _sintetizador.SpeakAsyncCancelAll();
                _sintetizador.SpeakAsync(frase);
            }
            catch (Exception excecao)
            {
                NotificarFalhaNaVoz(excecao.Message);
            }
        }

        private void NotificarFalhaNaVoz(string motivo)
        {
            var copia = FalhaNaVoz;
            if (copia != null)
            {
                copia(motivo);
            }
        }

        private static SpeechSynthesizer CriarSintetizadorEmPortugues()
        {
            try
            {
                var sintetizador = new SpeechSynthesizer();
                var voz = sintetizador.GetInstalledVoices()
                    .Where(instalada => instalada.Enabled)
                    .Select(instalada => instalada.VoiceInfo)
                    .FirstOrDefault(info => info.Culture.Equals(new CultureInfo(CULTURA_DA_VOZ)));

                if (voz == null)
                {
                    sintetizador.Dispose();
                    return null;
                }

                sintetizador.SelectVoice(voz.Name);
                return sintetizador;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
