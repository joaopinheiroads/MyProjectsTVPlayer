namespace ChamadorPessoas.Core.Classes
{
    public enum EstadoAtualizacao
    {
        SemNovidade,
        Pronta,
        Falhou
    }

    public class ResultadoAtualizacao
    {
        public const string PREFIXO_FALHA = "Não foi possível verificar a atualização: ";

        public static readonly ResultadoAtualizacao SemNovidade = new ResultadoAtualizacao(EstadoAtualizacao.SemNovidade, string.Empty, string.Empty, string.Empty);

        private ResultadoAtualizacao(EstadoAtualizacao estado, string versao, string caminho, string mensagem)
        {
            Estado = estado;
            Versao = versao;
            Caminho = caminho;
            Mensagem = mensagem;
        }

        public EstadoAtualizacao Estado { get; private set; }

        public string Versao { get; private set; }

        public string Caminho { get; private set; }

        public string Mensagem { get; private set; }

        public static ResultadoAtualizacao Pronta(string versao, string caminho)
        {
            return new ResultadoAtualizacao(EstadoAtualizacao.Pronta, versao, caminho, string.Empty);
        }

        public static ResultadoAtualizacao Falhou(string motivo)
        {
            return new ResultadoAtualizacao(EstadoAtualizacao.Falhou, string.Empty, string.Empty, PREFIXO_FALHA + motivo);
        }
    }
}
