using System;
using System.Globalization;
using System.Xml.Linq;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Infra.Licenca
{
    public static class FormatoDaLicenca
    {
        private const string RAIZ = "licenca";
        private const string TERMINAL = "terminal";
        private const string MAQUINA = "maquina";
        private const string EMITIDA_EM = "emitidaem";
        private const string VALIDA_ATE = "validaate";
        private const string ASSINATURA = "assinatura";
        private const string DECLARACAO_XML = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";

        public static LicencaAtivada Ler(string xml)
        {
            var raiz = XDocument.Parse(xml).Root;
            return new LicencaAtivada
            {
                TerminalId = int.Parse(Texto(raiz, TERMINAL), CultureInfo.InvariantCulture),
                MaquinaId = Texto(raiz, MAQUINA),
                EmitidaEm = ParaData(Texto(raiz, EMITIDA_EM)),
                ValidaAte = ParaDataOuNada(Texto(raiz, VALIDA_ATE)),
                Assinatura = Texto(raiz, ASSINATURA)
            };
        }

        public static string Escrever(LicencaAtivada licenca)
        {
            var raiz = new XElement(
                RAIZ,
                new XElement(TERMINAL, licenca.TerminalId.ToString(CultureInfo.InvariantCulture)),
                new XElement(MAQUINA, licenca.MaquinaId),
                new XElement(EMITIDA_EM, licenca.EmitidaEm.ToString(LicencaAtivada.FORMATO_DA_DATA, CultureInfo.InvariantCulture)),
                new XElement(VALIDA_ATE, licenca.ValidaAte.HasValue ? licenca.ValidaAte.Value.ToString(LicencaAtivada.FORMATO_DA_DATA, CultureInfo.InvariantCulture) : string.Empty),
                new XElement(ASSINATURA, licenca.Assinatura));

            return DECLARACAO_XML + raiz.ToString(SaveOptions.DisableFormatting);
        }

        private static string Texto(XElement raiz, string nome)
        {
            var elemento = raiz.Element(nome);
            return elemento == null ? string.Empty : elemento.Value.Trim();
        }

        private static DateTime ParaData(string texto)
        {
            return DateTime.ParseExact(texto, LicencaAtivada.FORMATO_DA_DATA, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }

        private static DateTime? ParaDataOuNada(string texto)
        {
            return texto.Length == 0 ? (DateTime?)null : ParaData(texto);
        }
    }
}
