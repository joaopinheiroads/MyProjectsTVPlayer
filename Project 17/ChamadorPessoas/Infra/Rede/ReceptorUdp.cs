using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;
using ChamadorPessoas.Core.Protocolo;

namespace ChamadorPessoas.Infra.Rede
{
    public class ReceptorUdp : IReceptorMensagem, IDisposable
    {
        private const string NOME_DA_THREAD = "Listener";

        private readonly ConfiguracaoGuiche _configuracao;
        private readonly object _trava = new object();
        private UdpClient _cliente;

        public ReceptorUdp(ConfiguracaoGuiche configuracao)
        {
            _configuracao = configuracao;
        }

        public event Action<string> MensagemRecebida;

        public event Action<string, string> MensagemRecebidaDe;

        public event Action<string> FalhaAoEscutar;

        public void Iniciar()
        {
            lock (_trava)
            {
                if (_cliente != null)
                {
                    return;
                }

                var cliente = Abrir();
                if (cliente == null)
                {
                    return;
                }

                _cliente = cliente;
                IniciarThread(cliente);
            }
        }

        public void Parar()
        {
            UdpClient cliente;
            lock (_trava)
            {
                cliente = _cliente;
                _cliente = null;
            }

            if (cliente != null)
            {
                cliente.Close();
            }
        }

        public void Dispose()
        {
            Parar();
        }

        private UdpClient Abrir()
        {
            try
            {
                return new UdpClient(Porta.Converter(_configuracao.PortaEntrada));
            }
            catch (Exception excecao)
            {
                Notificar(FalhaAoEscutar, excecao.Message);
                return null;
            }
        }

        private void IniciarThread(UdpClient cliente)
        {
            var thread = new Thread(() => Escutar(cliente));
            thread.IsBackground = true;
            thread.Name = NOME_DA_THREAD;
            thread.Start();
        }

        private void Escutar(UdpClient cliente)
        {
            var origem = new IPEndPoint(IPAddress.Any, 0);
            while (true)
            {
                byte[] dados;
                try
                {
                    dados = cliente.Receive(ref origem);
                }
                catch (Exception excecao)
                {
                    if (Ativo(cliente))
                    {
                        Notificar(FalhaAoEscutar, excecao.Message);
                        Parar();
                    }

                    return;
                }

                var texto = MensagemPwd.DeBytes(dados, dados.Length);
                Notificar(MensagemRecebida, texto);
                NotificarOrigem(texto, origem.Address.ToString());
            }
        }

        private void NotificarOrigem(string texto, string origem)
        {
            var copia = MensagemRecebidaDe;
            if (copia != null)
            {
                copia(texto, origem);
            }
        }

        private bool Ativo(UdpClient cliente)
        {
            lock (_trava)
            {
                return ReferenceEquals(_cliente, cliente);
            }
        }

        private static void Notificar(Action<string> evento, string texto)
        {
            var copia = evento;
            if (copia != null)
            {
                copia(texto);
            }
        }
    }
}
