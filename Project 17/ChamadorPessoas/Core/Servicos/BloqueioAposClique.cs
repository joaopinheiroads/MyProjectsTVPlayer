using System;

namespace ChamadorPessoas.Core.Servicos
{
    public class BloqueioAposClique
    {
        public static readonly TimeSpan DURACAO_PADRAO = TimeSpan.FromSeconds(3);

        private readonly Func<DateTime> _agora;
        private readonly TimeSpan _duracao;
        private DateTime? _liberadoEm;

        public BloqueioAposClique()
            : this(() => DateTime.Now)
        {
        }

        public BloqueioAposClique(Func<DateTime> agora)
            : this(agora, DURACAO_PADRAO)
        {
        }

        public BloqueioAposClique(Func<DateTime> agora, TimeSpan duracao)
        {
            if (agora == null)
            {
                throw new ArgumentNullException(nameof(agora));
            }

            _agora = agora;
            _duracao = duracao;
        }

        public TimeSpan Duracao => _duracao;

        public bool Bloqueado => _liberadoEm.HasValue && _agora() < _liberadoEm.Value;

        public bool TentarAcionar()
        {
            if (Bloqueado)
            {
                return false;
            }

            _liberadoEm = _agora() + _duracao;
            return true;
        }
    }
}
