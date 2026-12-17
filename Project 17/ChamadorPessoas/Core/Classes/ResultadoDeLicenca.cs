namespace ChamadorPessoas.Core.Classes
{
    public enum EstadoDeLicenca
    {
        Liberada,
        SemLicenca,
        AssinaturaInvalida,
        OutroDispositivo,
        Expirada
    }

    public class ResultadoDeLicenca
    {
        public const string MENSAGEM_SEM_LICENCA = "Este dispositivo ainda não foi ativado. Digite a chave de ativação.";
        public const string MENSAGEM_ASSINATURA_INVALIDA = "A licença deste dispositivo é inválida. Ative novamente com a chave.";
        public const string MENSAGEM_OUTRO_DISPOSITIVO = "A licença pertence a outro dispositivo. Ative este dispositivo com uma chave.";
        public const string MENSAGEM_EXPIRADA = "A licença deste dispositivo expirou. Ative novamente com uma chave.";

        public static readonly ResultadoDeLicenca Liberada = new ResultadoDeLicenca(EstadoDeLicenca.Liberada, string.Empty);
        public static readonly ResultadoDeLicenca SemLicenca = new ResultadoDeLicenca(EstadoDeLicenca.SemLicenca, MENSAGEM_SEM_LICENCA);
        public static readonly ResultadoDeLicenca AssinaturaInvalida = new ResultadoDeLicenca(EstadoDeLicenca.AssinaturaInvalida, MENSAGEM_ASSINATURA_INVALIDA);
        public static readonly ResultadoDeLicenca OutroDispositivo = new ResultadoDeLicenca(EstadoDeLicenca.OutroDispositivo, MENSAGEM_OUTRO_DISPOSITIVO);
        public static readonly ResultadoDeLicenca Expirada = new ResultadoDeLicenca(EstadoDeLicenca.Expirada, MENSAGEM_EXPIRADA);

        private ResultadoDeLicenca(EstadoDeLicenca estado, string mensagem)
        {
            Estado = estado;
            Mensagem = mensagem;
        }

        public EstadoDeLicenca Estado { get; private set; }

        public string Mensagem { get; private set; }

        public bool Liberado
        {
            get { return Estado == EstadoDeLicenca.Liberada; }
        }
    }
}
