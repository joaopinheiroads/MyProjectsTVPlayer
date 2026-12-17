using System;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Servicos
{
    public class ServicoDeLicenca
    {
        public const string CHAVE_VAZIA = "Digite a chave de ativação.";
        public const string RESPOSTA_INVALIDA = "A resposta do servidor de ativação não é válida para este dispositivo.";
        public const string PREFIXO_FALHA = "Não foi possível ativar agora: ";

        private readonly IRepositorioDeLicenca _repositorio;
        private readonly IClienteDeAtivacao _cliente;
        private readonly IVerificadorDeAssinatura _verificador;
        private readonly IIdentificadorDeMaquina _identificador;
        private readonly Func<DateTime> _agora;

        public ServicoDeLicenca(
            IRepositorioDeLicenca repositorio,
            IClienteDeAtivacao cliente,
            IVerificadorDeAssinatura verificador,
            IIdentificadorDeMaquina identificador)
            : this(repositorio, cliente, verificador, identificador, () => DateTime.Now, RegraDeLicenca.OBRIGATORIA)
        {
        }

        public ServicoDeLicenca(
            IRepositorioDeLicenca repositorio,
            IClienteDeAtivacao cliente,
            IVerificadorDeAssinatura verificador,
            IIdentificadorDeMaquina identificador,
            Func<DateTime> agora,
            bool obrigatoria)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException(nameof(repositorio));
            }

            if (cliente == null)
            {
                throw new ArgumentNullException(nameof(cliente));
            }

            if (verificador == null)
            {
                throw new ArgumentNullException(nameof(verificador));
            }

            if (identificador == null)
            {
                throw new ArgumentNullException(nameof(identificador));
            }

            if (agora == null)
            {
                throw new ArgumentNullException(nameof(agora));
            }

            _repositorio = repositorio;
            _cliente = cliente;
            _verificador = verificador;
            _identificador = identificador;
            _agora = agora;
            Obrigatoria = obrigatoria;
        }

        public bool Obrigatoria { get; private set; }

        public ResultadoDeLicenca Verificar()
        {
            if (!Obrigatoria)
            {
                return ResultadoDeLicenca.Liberada;
            }

            try
            {
                return Avaliar(CarregarOuNada());
            }
            catch (Exception)
            {
                return ResultadoDeLicenca.SemLicenca;
            }
        }

        public async Task<ResultadoDeAtivacao> AtivarAsync(string chaveDigitada)
        {
            if (string.IsNullOrWhiteSpace(chaveDigitada))
            {
                return ResultadoDeAtivacao.Falha(CHAVE_VAZIA);
            }

            try
            {
                var resposta = await _cliente.AtivarAsync(chaveDigitada.Trim(), _identificador.Obter()).ConfigureAwait(false);
                if (!resposta.Sucesso)
                {
                    return resposta;
                }

                if (!Avaliar(resposta.Licenca).Liberado)
                {
                    return ResultadoDeAtivacao.Falha(RESPOSTA_INVALIDA);
                }

                _repositorio.Salvar(resposta.Licenca);
                return resposta;
            }
            catch (Exception excecao)
            {
                return ResultadoDeAtivacao.Falha(PREFIXO_FALHA + excecao.Message);
            }
        }

        private LicencaAtivada CarregarOuNada()
        {
            try
            {
                return _repositorio.Carregar();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private ResultadoDeLicenca Avaliar(LicencaAtivada licenca)
        {
            if (licenca == null)
            {
                return ResultadoDeLicenca.SemLicenca;
            }

            if (!_verificador.Confere(licenca.TextoAssinado(), licenca.Assinatura))
            {
                return ResultadoDeLicenca.AssinaturaInvalida;
            }

            if (!string.Equals(licenca.MaquinaId, _identificador.Obter(), StringComparison.Ordinal))
            {
                return ResultadoDeLicenca.OutroDispositivo;
            }

            if (licenca.ValidaAte.HasValue && licenca.ValidaAte.Value <= _agora())
            {
                return ResultadoDeLicenca.Expirada;
            }

            return ResultadoDeLicenca.Liberada;
        }
    }
}
