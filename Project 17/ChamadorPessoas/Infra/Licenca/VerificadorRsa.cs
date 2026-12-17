using System;
using System.Security.Cryptography;
using System.Text;
using ChamadorPessoas.Core.Interfaces;

namespace ChamadorPessoas.Infra.Licenca
{
    public class VerificadorRsa : IVerificadorDeAssinatura
    {
        private const string ALGORITMO_DO_HASH = "SHA256";

        private readonly string _chavePublicaXml;

        public VerificadorRsa(string chavePublicaXml)
        {
            if (chavePublicaXml == null)
            {
                throw new ArgumentNullException(nameof(chavePublicaXml));
            }

            using (var rsa = NovoProvedor(chavePublicaXml))
            {
            }

            _chavePublicaXml = chavePublicaXml;
        }

        public bool Confere(string texto, string assinatura)
        {
            if (string.IsNullOrEmpty(texto) || string.IsNullOrWhiteSpace(assinatura))
            {
                return false;
            }

            try
            {
                var bytesDaAssinatura = Convert.FromBase64String(assinatura.Trim());
                using (var rsa = NovoProvedor(_chavePublicaXml))
                {
                    return rsa.VerifyData(Encoding.UTF8.GetBytes(texto), ALGORITMO_DO_HASH, bytesDaAssinatura);
                }
            }
            catch (FormatException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        private static RSACryptoServiceProvider NovoProvedor(string chavePublicaXml)
        {
            var rsa = new RSACryptoServiceProvider();
            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(chavePublicaXml);
            return rsa;
        }
    }
}
