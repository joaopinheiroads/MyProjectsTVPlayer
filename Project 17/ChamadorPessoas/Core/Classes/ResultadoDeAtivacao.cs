namespace ChamadorPessoas.Core.Classes
{
    public class ResultadoDeAtivacao
    {
        private ResultadoDeAtivacao(bool sucesso, string mensagem, LicencaAtivada licenca)
        {
            Sucesso = sucesso;
            Mensagem = mensagem;
            Licenca = licenca;
        }

        public bool Sucesso { get; private set; }

        public string Mensagem { get; private set; }

        public LicencaAtivada Licenca { get; private set; }

        public static ResultadoDeAtivacao Ok(LicencaAtivada licenca)
        {
            return new ResultadoDeAtivacao(true, string.Empty, licenca);
        }

        public static ResultadoDeAtivacao Falha(string mensagem)
        {
            return new ResultadoDeAtivacao(false, mensagem, null);
        }
    }
}
