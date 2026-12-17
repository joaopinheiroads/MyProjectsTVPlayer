using System.Net;
using System.Net.Sockets;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;
using ChamadorPessoas.Core.Protocolo;

namespace ChamadorPessoas.Infra.Rede
{
    public class EnviadorUdp : IEnviadorMensagem, IEnviadorDireto
    {
        private readonly ConfiguracaoGuiche _configuracao;

        public EnviadorUdp(ConfiguracaoGuiche configuracao)
        {
            _configuracao = configuracao;
        }

        public void Enviar(string mensagem)
        {
            Transmitir(EnderecoDestino.Resolver(_configuracao), mensagem);
        }

        public void EnviarPara(string endereco, string mensagem)
        {
            Transmitir(IPAddress.Parse(endereco), mensagem);
        }

        private void Transmitir(IPAddress endereco, string mensagem)
        {
            var destino = new IPEndPoint(endereco, Porta.Converter(_configuracao.PortaSaida));
            var dados = MensagemPwd.ParaBytes(mensagem);

            using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
            {
                socket.EnableBroadcast = true;
                socket.SendTo(dados, destino);
            }
        }
    }
}
