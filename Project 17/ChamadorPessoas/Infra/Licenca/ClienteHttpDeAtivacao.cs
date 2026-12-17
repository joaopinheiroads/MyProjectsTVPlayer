using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;
using ChamadorPessoas.Core.Classes;
using ChamadorPessoas.Core.Interfaces;
using ChamadorPessoas.Infra.Rede;

namespace ChamadorPessoas.Infra.Licenca
{
    public class ClienteHttpDeAtivacao : IClienteDeAtivacao
    {
        public const string MENSAGEM_LICENCA_ILEGIVEL = "O servidor devolveu uma licença que não pôde ser lida.";
        public const string MENSAGEM_SEM_RESPOSTA = "O servidor de ativação não respondeu como esperado.";

        private const string CAMPO_CHAVE = "chave";
        private const string CAMPO_MAQUINA = "maquina";
        private const int TIMEOUT_EM_SEGUNDOS = 30;

        private readonly Uri _servico;
        private readonly HttpClient _http;

        public ClienteHttpDeAtivacao(string urlDoServico)
        {
            _servico = new Uri(urlDoServico);
            ProtocoloTls.Habilitar();
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(TIMEOUT_EM_SEGUNDOS) };
        }

        public async Task<ResultadoDeAtivacao> AtivarAsync(string chave, string maquinaId)
        {
            var campos = new[]
            {
                new KeyValuePair<string, string>(CAMPO_CHAVE, chave),
                new KeyValuePair<string, string>(CAMPO_MAQUINA, maquinaId)
            };

            using (var conteudo = new FormUrlEncodedContent(campos))
            using (var resposta = await _http.PostAsync(_servico, conteudo).ConfigureAwait(false))
            {
                var corpo = await resposta.Content.ReadAsStringAsync().ConfigureAwait(false);
                return resposta.StatusCode == HttpStatusCode.OK
                    ? ConverterLicenca(corpo)
                    : ResultadoDeAtivacao.Falha(MensagemDoServidor(resposta.StatusCode, corpo));
            }
        }

        private static ResultadoDeAtivacao ConverterLicenca(string xml)
        {
            try
            {
                return ResultadoDeAtivacao.Ok(FormatoDaLicenca.Ler(xml));
            }
            catch (FormatException)
            {
                return ResultadoDeAtivacao.Falha(MENSAGEM_LICENCA_ILEGIVEL);
            }
            catch (OverflowException)
            {
                return ResultadoDeAtivacao.Falha(MENSAGEM_LICENCA_ILEGIVEL);
            }
            catch (XmlException)
            {
                return ResultadoDeAtivacao.Falha(MENSAGEM_LICENCA_ILEGIVEL);
            }
        }

        private static string MensagemDoServidor(HttpStatusCode status, string corpo)
        {
            var doHandler = status == HttpStatusCode.BadRequest || status == HttpStatusCode.InternalServerError;
            return doHandler && !string.IsNullOrWhiteSpace(corpo) ? corpo.Trim() : MENSAGEM_SEM_RESPOSTA;
        }
    }
}
