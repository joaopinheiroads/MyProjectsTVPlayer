using System;
using System.Threading.Tasks;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Core.Servicos
{
    public class ServicoDeAtualizacao
    {
        public const string MANIFESTO_INVALIDO = "o manifesto de atualização está incompleto ou com versão inválida.";
        public const string HASH_DIFERENTE = "o pacote baixado não confere com o hash do manifesto e foi descartado.";

        private readonly IFonteDeAtualizacao _fonte;
        private readonly IConferenciaDePacote _conferencia;
        private readonly Version _versaoAtual;

        public ServicoDeAtualizacao(IFonteDeAtualizacao fonte, IConferenciaDePacote conferencia, Version versaoAtual)
        {
            if (fonte == null)
            {
                throw new ArgumentNullException(nameof(fonte));
            }

            if (conferencia == null)
            {
                throw new ArgumentNullException(nameof(conferencia));
            }

            if (versaoAtual == null)
            {
                throw new ArgumentNullException(nameof(versaoAtual));
            }

            _fonte = fonte;
            _conferencia = conferencia;
            _versaoAtual = Normalizar(versaoAtual);
        }

        public async Task<ResultadoAtualizacao> VerificarAsync()
        {
            try
            {
                var pacote = await _fonte.ObterUltimoAsync().ConfigureAwait(false);
                if (pacote == null)
                {
                    return ResultadoAtualizacao.SemNovidade;
                }

                Version disponivel;
                if (!ManifestoCompleto(pacote) || !Version.TryParse(pacote.Versao, out disponivel))
                {
                    return ResultadoAtualizacao.Falhou(MANIFESTO_INVALIDO);
                }

                if (Normalizar(disponivel) <= _versaoAtual)
                {
                    return ResultadoAtualizacao.SemNovidade;
                }

                var caminho = await _fonte.BaixarAsync(pacote).ConfigureAwait(false);
                if (!_conferencia.Confere(caminho, pacote.Sha256))
                {
                    _fonte.Descartar(caminho);
                    return ResultadoAtualizacao.Falhou(HASH_DIFERENTE);
                }

                return ResultadoAtualizacao.Pronta(pacote.Versao, caminho);
            }
            catch (Exception excecao)
            {
                return ResultadoAtualizacao.Falhou(excecao.Message);
            }
        }

        private static bool ManifestoCompleto(PacoteDeAtualizacao pacote)
        {
            return !string.IsNullOrWhiteSpace(pacote.Versao)
                && !string.IsNullOrWhiteSpace(pacote.Url)
                && !string.IsNullOrWhiteSpace(pacote.Sha256);
        }

        private static Version Normalizar(Version versao)
        {
            return new Version(versao.Major, versao.Minor, Math.Max(versao.Build, 0), Math.Max(versao.Revision, 0));
        }
    }
}
