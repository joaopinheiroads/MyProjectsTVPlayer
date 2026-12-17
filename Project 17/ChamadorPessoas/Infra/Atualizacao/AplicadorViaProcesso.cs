using System;
using System.Diagnostics;
using System.IO;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Infra.Atualizacao
{
    public class AplicadorViaProcesso : IAplicadorDeAtualizacao
    {
        private const string PREFIXO_DA_PASTA = "chamador-atualizador-";

        private readonly string _atualizador;
        private readonly string _pastaDeInstalacao;
        private readonly string _executavelParaReabrir;
        private readonly int _idDoProcesso;

        public AplicadorViaProcesso(string atualizador, string pastaDeInstalacao, string executavelParaReabrir, int idDoProcesso)
        {
            _atualizador = atualizador;
            _pastaDeInstalacao = pastaDeInstalacao;
            _executavelParaReabrir = executavelParaReabrir;
            _idDoProcesso = idDoProcesso;
        }

        public void Aplicar(string caminhoDoPacote)
        {
            if (!File.Exists(_atualizador))
            {
                throw new FileNotFoundException("Atualizador não encontrado.", _atualizador);
            }

            if (!File.Exists(caminhoDoPacote))
            {
                throw new FileNotFoundException("Pacote de atualização não encontrado.", caminhoDoPacote);
            }

            var copia = CopiarParaPastaTemporaria();
            var inicio = new ProcessStartInfo(copia, ArgumentosDoAtualizador.Montar(caminhoDoPacote, _pastaDeInstalacao, _idDoProcesso, _executavelParaReabrir))
            {
                WorkingDirectory = Path.GetDirectoryName(copia),
                UseShellExecute = false
            };

            using (var processo = Process.Start(inicio))
            {
                if (processo == null)
                {
                    throw new InvalidOperationException("Não foi possível iniciar o atualizador.");
                }
            }
        }

        private string CopiarParaPastaTemporaria()
        {
            var pasta = Path.Combine(Path.GetTempPath(), PREFIXO_DA_PASTA + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(pasta);
            var copia = Path.Combine(pasta, Path.GetFileName(_atualizador));
            File.Copy(_atualizador, copia);
            return copia;
        }
    }
}
