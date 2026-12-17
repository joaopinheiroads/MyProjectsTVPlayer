using System;
using System.IO;
using System.Media;

namespace ChamadorPessoas.Painel.Aviso
{
    public class ReprodutorDoSinal : IDisposable
    {
        private readonly SoundPlayer _player;

        public ReprodutorDoSinal(byte[] wav)
        {
            _player = new SoundPlayer(new MemoryStream(wav));
            CarregarSemFalhar();
        }

        public void Tocar()
        {
            Executar(_player.Play);
        }

        public void TocarAteOFim()
        {
            Executar(_player.PlaySync);
        }

        public void Dispose()
        {
            _player.Dispose();
        }

        private void CarregarSemFalhar()
        {
            try
            {
                _player.Load();
            }
            catch (Exception)
            {
            }
        }

        private static void Executar(Action tocar)
        {
            try
            {
                tocar();
            }
            catch (Exception)
            {
                SystemSounds.Beep.Play();
            }
        }
    }
}
