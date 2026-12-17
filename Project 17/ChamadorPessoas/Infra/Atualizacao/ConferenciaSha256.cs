using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Infra.Atualizacao
{
    public class ConferenciaSha256 : IConferenciaDePacote
    {
        public bool Confere(string caminho, string sha256Esperado)
        {
            if (string.IsNullOrWhiteSpace(sha256Esperado) || !File.Exists(caminho))
            {
                return false;
            }

            return string.Equals(Calcular(caminho), sha256Esperado.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static string Calcular(string caminho)
        {
            using (var fluxo = File.OpenRead(caminho))
            using (var algoritmo = SHA256.Create())
            {
                return EmHexadecimal(algoritmo.ComputeHash(fluxo));
            }
        }

        private static string EmHexadecimal(byte[] bytes)
        {
            var texto = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes)
            {
                texto.Append(b.ToString("x2"));
            }

            return texto.ToString();
        }
    }
}
