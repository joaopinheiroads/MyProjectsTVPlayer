using System;
using System.Globalization;

namespace ChamadorPessoas.Core.Classes
{
    public class LicencaAtivada
    {
        public const string FORMATO_DA_DATA = "yyyy-MM-ddTHH:mm:ss";
        private const string SEPARADOR_DO_TEXTO_ASSINADO = "|";

        public int TerminalId { get; set; }

        public string MaquinaId { get; set; }

        public DateTime EmitidaEm { get; set; }

        public DateTime? ValidaAte { get; set; }

        public string Assinatura { get; set; }

        public string TextoAssinado()
        {
            return string.Join(
                SEPARADOR_DO_TEXTO_ASSINADO,
                TerminalId.ToString(CultureInfo.InvariantCulture),
                MaquinaId,
                EmitidaEm.ToString(FORMATO_DA_DATA, CultureInfo.InvariantCulture),
                ValidaAte.HasValue ? ValidaAte.Value.ToString(FORMATO_DA_DATA, CultureInfo.InvariantCulture) : string.Empty);
        }
    }
}
