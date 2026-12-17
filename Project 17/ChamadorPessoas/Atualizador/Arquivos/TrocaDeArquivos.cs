using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace ChamadorPessoas.Atualizador.Arquivos
{
    public class TrocaDeArquivos
    {
        private const string PREFIXO_DA_AREA = "chamador-troca-";
        private const string PASTA_DOS_NOVOS = "novo";
        private const string PASTA_DOS_ANTERIORES = "anterior";
        private const int TENTATIVAS = 3;
        private const int ESPERA_ENTRE_TENTATIVAS_EM_MS = 200;

        private static readonly char[] SEPARADORES = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };

        public void Aplicar(string pacote, string pasta, string nomeDoAplicativo)
        {
            pasta = pasta.TrimEnd(SEPARADORES);
            var area = Path.Combine(Path.GetTempPath(), PREFIXO_DA_AREA + Guid.NewGuid().ToString("N"));
            var novos = Path.Combine(area, PASTA_DOS_NOVOS);
            var anteriores = Path.Combine(area, PASTA_DOS_ANTERIORES);

            try
            {
                ExtratorDeZip.Extrair(pacote, novos);
                var origem = OrigemDosArquivos(novos, nomeDoAplicativo);
                GuardarAnteriores(pasta, anteriores);
                Substituir(origem, pasta, anteriores);
            }
            finally
            {
                ApagarSemFalhar(area);
            }
        }

        private static string OrigemDosArquivos(string novos, string nomeDoAplicativo)
        {
            var subpasta = Path.Combine(novos, nomeDoAplicativo);
            return Directory.Exists(subpasta) ? subpasta : novos;
        }

        private void GuardarAnteriores(string pasta, string anteriores)
        {
            Directory.CreateDirectory(anteriores);
            foreach (var relativo in ArquivosDe(pasta).Where(r => !ItensPreservados.Preserva(r)))
            {
                CopiarArquivo(Path.Combine(pasta, relativo), Path.Combine(anteriores, relativo));
            }
        }

        private void Substituir(string origem, string pasta, string anteriores)
        {
            var criados = new List<string>();
            try
            {
                foreach (var relativo in ArquivosDe(origem).Where(r => !ItensPreservados.Preserva(r)))
                {
                    var destino = Path.Combine(pasta, relativo);
                    if (!File.Exists(destino))
                    {
                        criados.Add(destino);
                    }

                    CopiarArquivo(Path.Combine(origem, relativo), destino);
                }
            }
            catch
            {
                Restaurar(anteriores, pasta, criados);
                throw;
            }
        }

        private void Restaurar(string anteriores, string pasta, IEnumerable<string> criados)
        {
            foreach (var relativo in ArquivosDe(anteriores))
            {
                CopiarArquivo(Path.Combine(anteriores, relativo), Path.Combine(pasta, relativo));
            }

            foreach (var criado in criados)
            {
                ApagarSemFalhar(criado);
            }
        }

        private static IEnumerable<string> ArquivosDe(string raiz)
        {
            raiz = raiz.TrimEnd(SEPARADORES);
            return Directory.GetFiles(raiz, "*", SearchOption.AllDirectories)
                .Select(caminho => caminho.Substring(raiz.Length).TrimStart(SEPARADORES))
                .ToList();
        }

        private static void CopiarArquivo(string origem, string destino)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destino));
            for (var tentativa = 1; ; tentativa++)
            {
                try
                {
                    File.Copy(origem, destino, true);
                    return;
                }
                catch (IOException)
                {
                    if (tentativa >= TENTATIVAS)
                    {
                        throw;
                    }

                    Thread.Sleep(ESPERA_ENTRE_TENTATIVAS_EM_MS);
                }
            }
        }

        private static void ApagarSemFalhar(string caminho)
        {
            try
            {
                if (Directory.Exists(caminho))
                {
                    Directory.Delete(caminho, true);
                }
                else if (File.Exists(caminho))
                {
                    File.Delete(caminho);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
