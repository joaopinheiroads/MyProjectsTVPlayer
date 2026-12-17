using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;
using ChamadorPessoas.Core.Protocolo;

namespace ChamadorPessoas.Core.Servicos
{
    public class ConfirmadorDeEntrega : IConfirmadorDeEntrega
    {
        public static readonly TimeSpan ESPERA_PADRAO = TimeSpan.FromMilliseconds(1500);
        public static readonly TimeSpan VALIDADE_DO_PAINEL = TimeSpan.FromMinutes(10);
        public static readonly TimeSpan TOLERANCIA_DE_INICIO = TimeSpan.FromSeconds(1);
        public static readonly TimeSpan RETENCAO_DA_CONFIRMACAO = TimeSpan.FromMinutes(1);

        private readonly IEnviadorMensagem _enviador;
        private readonly IEnviadorDireto _direto;
        private readonly IEspera _espera;
        private readonly Func<DateTime> _agora;
        private readonly TimeSpan _tempoDeEspera;
        private readonly int _quantidadeDePaineis;
        private readonly object _trava = new object();
        private readonly Dictionary<string, DateTime> _paineisVistos = new Dictionary<string, DateTime>();
        private readonly List<Confirmacao> _confirmacoes = new List<Confirmacao>();

        public ConfirmadorDeEntrega(IEnviadorMensagem enviador, IEnviadorDireto direto, IEspera espera)
            : this(enviador, direto, espera, ConfiguracaoPaineis.QUANTIDADE_PADRAO)
        {
        }

        public ConfirmadorDeEntrega(IEnviadorMensagem enviador, IEnviadorDireto direto, IEspera espera, int quantidadeDePaineis)
            : this(enviador, direto, espera, () => DateTime.Now, ESPERA_PADRAO, quantidadeDePaineis)
        {
        }

        public ConfirmadorDeEntrega(IEnviadorMensagem enviador, IEnviadorDireto direto, IEspera espera, Func<DateTime> agora, TimeSpan tempoDeEspera)
            : this(enviador, direto, espera, agora, tempoDeEspera, ConfiguracaoPaineis.QUANTIDADE_PADRAO)
        {
        }

        public ConfirmadorDeEntrega(IEnviadorMensagem enviador, IEnviadorDireto direto, IEspera espera, Func<DateTime> agora, TimeSpan tempoDeEspera, int quantidadeDePaineis)
        {
            if (enviador == null)
            {
                throw new ArgumentNullException(nameof(enviador));
            }

            if (direto == null)
            {
                throw new ArgumentNullException(nameof(direto));
            }

            if (espera == null)
            {
                throw new ArgumentNullException(nameof(espera));
            }

            if (agora == null)
            {
                throw new ArgumentNullException(nameof(agora));
            }

            _enviador = enviador;
            _direto = direto;
            _espera = espera;
            _agora = agora;
            _tempoDeEspera = tempoDeEspera;
            _quantidadeDePaineis = quantidadeDePaineis;
        }

        public void Registrar(string mensagem, string origem)
        {
            ChamadaAtual chamada;
            if (!MensagemPwd.TentarLerConfirmacao(mensagem, out chamada))
            {
                return;
            }

            var agora = _agora();
            lock (_trava)
            {
                _paineisVistos[origem] = agora;
                _confirmacoes.RemoveAll(confirmacao => agora - confirmacao.Em > RETENCAO_DA_CONFIRMACAO);
                _confirmacoes.Add(new Confirmacao(Chave(chamada), origem, agora));
            }
        }

        public async Task<ResultadoEntrega> AcompanharAsync(string mensagem)
        {
            ChamadaAtual chamada;
            if (!MensagemPwd.TentarLerChamada(mensagem, out chamada))
            {
                return ResultadoEntrega.NaoVerificada;
            }

            var chave = Chave(chamada);
            var inicio = _agora() - TOLERANCIA_DE_INICIO;
            var esperados = PaineisEsperados();

            await _espera.AguardarAsync(_tempoDeEspera);
            var confirmados = Confirmados(chave, inicio);
            if (!Reenviar(mensagem, esperados, confirmados))
            {
                return Resultado(esperados, confirmados);
            }

            await _espera.AguardarAsync(_tempoDeEspera);
            return Resultado(esperados, Confirmados(chave, inicio));
        }

        private bool Reenviar(string mensagem, List<string> esperados, HashSet<string> confirmados)
        {
            var faltantes = Faltantes(esperados, confirmados);
            if (faltantes.Count == 0 && confirmados.Count >= _quantidadeDePaineis)
            {
                return false;
            }

            if (TotalConhecido(esperados, confirmados) < _quantidadeDePaineis)
            {
                _enviador.Enviar(mensagem);
                return true;
            }

            foreach (var endereco in faltantes)
            {
                _direto.EnviarPara(endereco, mensagem);
            }

            return faltantes.Count > 0;
        }

        private ResultadoEntrega Resultado(List<string> esperados, HashSet<string> confirmados)
        {
            if (confirmados.Count == 0)
            {
                return ResultadoEntrega.SemResposta;
            }

            var total = Math.Max(_quantidadeDePaineis, TotalConhecido(esperados, confirmados));
            if (confirmados.Count >= total)
            {
                return ResultadoEntrega.Confirmada(confirmados.Count);
            }

            return ResultadoEntrega.Parcial(confirmados.Count, total, Faltantes(esperados, confirmados));
        }

        private static int TotalConhecido(List<string> esperados, HashSet<string> confirmados)
        {
            return esperados.Union(confirmados).Count();
        }

        private static List<string> Faltantes(List<string> esperados, HashSet<string> confirmados)
        {
            return esperados.Where(endereco => !confirmados.Contains(endereco)).ToList();
        }

        private List<string> PaineisEsperados()
        {
            var agora = _agora();
            lock (_trava)
            {
                return _paineisVistos
                    .Where(visto => agora - visto.Value <= VALIDADE_DO_PAINEL)
                    .Select(visto => visto.Key)
                    .OrderBy(endereco => endereco, StringComparer.Ordinal)
                    .ToList();
            }
        }

        private HashSet<string> Confirmados(string chave, DateTime desde)
        {
            lock (_trava)
            {
                var enderecos = _confirmacoes
                    .Where(confirmacao => confirmacao.Chave == chave && confirmacao.Em >= desde)
                    .Select(confirmacao => confirmacao.Origem);
                return new HashSet<string>(enderecos);
            }
        }

        private static string Chave(ChamadaAtual chamada)
        {
            return chamada.Guiche + MensagemPwd.SEPARADOR + chamada.Valor;
        }

        private sealed class Confirmacao
        {
            public Confirmacao(string chave, string origem, DateTime em)
            {
                Chave = chave;
                Origem = origem;
                Em = em;
            }

            public string Chave { get; private set; }

            public string Origem { get; private set; }

            public DateTime Em { get; private set; }
        }
    }
}
