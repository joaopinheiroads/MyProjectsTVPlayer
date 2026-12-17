using System;
using System.IO;
using System.Linq;

namespace ChamadorPessoas.Atualizador.Arquivos
{
    public static class ItensPreservados
    {
        public const string ARQUIVO_DE_LOG = "atualizador.log";

        private static readonly string[] ARQUIVOS =
        {
            "config.xml", "fila.xml", "guiche.xml", "audio.xml", "paineis.xml", "atualizacao.xml", "licenca.xml", ARQUIVO_DE_LOG
        };

        private static readonly string[] PASTAS = { "historico" };

        private static readonly char[] SEPARADORES = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };

        public static bool Preserva(string caminhoRelativo)
        {
            var partes = caminhoRelativo.Split(SEPARADORES, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 0)
            {
                return false;
            }

            if (partes.Length == 1)
            {
                return ARQUIVOS.Contains(partes[0], StringComparer.OrdinalIgnoreCase);
            }

            return PASTAS.Contains(partes[0], StringComparer.OrdinalIgnoreCase);
        }
    }
}
