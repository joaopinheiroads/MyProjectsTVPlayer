using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using ChamadorPessoas.Core.Formulario;
using ChamadorPessoas.Core.Servicos;
using ChamadorPessoas.Infra.Arquivos;
using ChamadorPessoas.Infra.Versao;

namespace ChamadorPessoas.Infra.Atualizacao
{
    public static class MontadorDeAtualizacao
    {
        private const string ARQUIVO_DE_CONFIGURACAO = "atualizacao.xml";
        private const string ATUALIZADOR = "Atualizador.exe";
        private const string PASTA_DE_DOWNLOAD = "ChamadorPessoas-atualizacao";

        public static ControladorDeAtualizacao Montar(string pastaDeInstalacao)
        {
            var configuracao = new AtualizacaoXml(Path.Combine(pastaDeInstalacao, ARQUIVO_DE_CONFIGURACAO)).Carregar();
            if (!configuracao.Ligada || !Uri.IsWellFormedUriString(configuracao.UrlDoManifesto, UriKind.Absolute))
            {
                return null;
            }

            var fonte = new FonteHttpDeAtualizacao(configuracao.UrlDoManifesto, Path.Combine(Path.GetTempPath(), PASTA_DE_DOWNLOAD));
            var servico = new ServicoDeAtualizacao(fonte, new ConferenciaSha256(), VersaoDoPrograma.Atual());
            var aplicador = new AplicadorViaProcesso(
                Path.Combine(pastaDeInstalacao, ATUALIZADOR),
                pastaDeInstalacao,
                Assembly.GetEntryAssembly().Location,
                Process.GetCurrentProcess().Id);

            return new ControladorDeAtualizacao(servico, aplicador);
        }
    }
}
