using System;
using System.IO;
using System.IO.Compression;

namespace ChamadorPessoas.Atualizador.Arquivos
{
    public static class ExtratorDeZip
    {
        public static void Extrair(string zip, string destino)
        {
            var raiz = Path.GetFullPath(destino).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            Directory.CreateDirectory(raiz);

            using (var fluxo = File.OpenRead(zip))
            using (var arquivo = new ZipArchive(fluxo, ZipArchiveMode.Read))
            {
                foreach (var entrada in arquivo.Entries)
                {
                    ExtrairEntrada(entrada, raiz);
                }
            }
        }

        private static void ExtrairEntrada(ZipArchiveEntry entrada, string raiz)
        {
            var caminho = Path.GetFullPath(Path.Combine(raiz, entrada.FullName));
            if (!caminho.StartsWith(raiz, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("O pacote tem um arquivo fora da pasta de destino: " + entrada.FullName);
            }

            if (string.IsNullOrEmpty(entrada.Name))
            {
                Directory.CreateDirectory(caminho);
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            using (var origem = entrada.Open())
            using (var saida = File.Create(caminho))
            {
                origem.CopyTo(saida);
            }
        }
    }
}
