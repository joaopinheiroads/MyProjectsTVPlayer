using System.Collections.Generic;
using System.Linq;

namespace ChamadorPessoas.Core.Classes
{
    public enum EstadoEntrega
    {
        NaoVerificada,
        Confirmada,
        Parcial,
        SemResposta,
        Falha
    }

    public class ResultadoEntrega
    {
        public const string TEXTO_SEM_RESPOSTA = "Nenhum Painel confirmou a chamada.";
        public const string PREFIXO_FALHA = "Não foi possível verificar a entrega: ";

        public static readonly ResultadoEntrega NaoVerificada = new ResultadoEntrega(EstadoEntrega.NaoVerificada, 0, new string[0], string.Empty);
        public static readonly ResultadoEntrega SemResposta = new ResultadoEntrega(EstadoEntrega.SemResposta, 0, new string[0], TEXTO_SEM_RESPOSTA);

        private ResultadoEntrega(EstadoEntrega estado, int confirmados, IReadOnlyList<string> faltantes, string texto)
        {
            Estado = estado;
            Confirmados = confirmados;
            Faltantes = faltantes;
            Texto = texto;
        }

        public EstadoEntrega Estado { get; private set; }

        public int Confirmados { get; private set; }

        public IReadOnlyList<string> Faltantes { get; private set; }

        public string Texto { get; private set; }

        public static ResultadoEntrega Confirmada(int confirmados)
        {
            var texto = confirmados == 1 ? "Entregue a 1 Painel." : "Entregue a " + confirmados + " Painéis.";
            return new ResultadoEntrega(EstadoEntrega.Confirmada, confirmados, new string[0], texto);
        }

        public static ResultadoEntrega Parcial(int confirmados, IReadOnlyList<string> faltantes)
        {
            return Parcial(confirmados, confirmados + faltantes.Count, faltantes);
        }

        public static ResultadoEntrega Parcial(int confirmados, int esperados, IReadOnlyList<string> faltantes)
        {
            var todosOsFaltantesSaoConhecidos = faltantes.Count > 0 && faltantes.Count == esperados - confirmados;
            var texto = todosOsFaltantesSaoConhecidos ? TextoDosFaltantes(faltantes) : TextoDaContagem(confirmados, esperados);
            return new ResultadoEntrega(EstadoEntrega.Parcial, confirmados, faltantes, texto);
        }

        public static ResultadoEntrega Falha(string motivo)
        {
            return new ResultadoEntrega(EstadoEntrega.Falha, 0, new string[0], PREFIXO_FALHA + motivo);
        }

        private static string TextoDosFaltantes(IReadOnlyList<string> faltantes)
        {
            var lista = string.Join(", ", faltantes.ToArray());
            return faltantes.Count == 1 ? "Painel " + lista + " não confirmou." : "Painéis " + lista + " não confirmaram.";
        }

        private static string TextoDaContagem(int confirmados, int esperados)
        {
            return confirmados + " de " + esperados + " Painéis confirmaram.";
        }
    }
}
