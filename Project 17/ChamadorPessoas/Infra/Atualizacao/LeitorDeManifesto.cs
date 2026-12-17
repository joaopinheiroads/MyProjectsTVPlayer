using System.Xml.Linq;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Infra.Atualizacao
{
    public static class LeitorDeManifesto
    {
        private const string VERSAO = "versao";
        private const string URL = "url";
        private const string SHA256 = "sha256";

        public static PacoteDeAtualizacao Ler(string xml)
        {
            var raiz = XDocument.Parse(xml).Root;
            return new PacoteDeAtualizacao
            {
                Versao = Texto(raiz, VERSAO),
                Url = Texto(raiz, URL),
                Sha256 = Texto(raiz, SHA256)
            };
        }

        private static string Texto(XElement raiz, string nome)
        {
            var elemento = raiz.Element(nome);
            return elemento == null ? string.Empty : elemento.Value.Trim();
        }
    }
}
