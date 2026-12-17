using System;
using ChamadorPessoas.Core.Formulario;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Servicos
{
    public class RespondedorDeConfirmacao
    {
        public const int ATRASO_MAXIMO_EM_MS = 150;

        private readonly ControladorPainel _controlador;
        private readonly IEnviadorDireto _envio;
        private readonly IAgendador _agendador;
        private readonly Func<TimeSpan> _atraso;

        public RespondedorDeConfirmacao(ControladorPainel controlador, IEnviadorDireto envio, IAgendador agendador)
            : this(controlador, envio, agendador, AtrasoAleatorio())
        {
        }

        public RespondedorDeConfirmacao(ControladorPainel controlador, IEnviadorDireto envio, IAgendador agendador, Func<TimeSpan> atraso)
        {
            if (controlador == null)
            {
                throw new ArgumentNullException(nameof(controlador));
            }

            if (envio == null)
            {
                throw new ArgumentNullException(nameof(envio));
            }

            if (agendador == null)
            {
                throw new ArgumentNullException(nameof(agendador));
            }

            if (atraso == null)
            {
                throw new ArgumentNullException(nameof(atraso));
            }

            _controlador = controlador;
            _envio = envio;
            _agendador = agendador;
            _atraso = atraso;
        }

        public void Responder(string mensagem, string origem)
        {
            var confirmacao = _controlador.Confirmacao(mensagem);
            if (confirmacao == null)
            {
                return;
            }

            _agendador.Depois(_atraso(), () => _envio.EnviarPara(origem, confirmacao));
        }

        private static Func<TimeSpan> AtrasoAleatorio()
        {
            var sorteio = new Random();
            return () => TimeSpan.FromMilliseconds(sorteio.Next(ATRASO_MAXIMO_EM_MS + 1));
        }
    }
}
