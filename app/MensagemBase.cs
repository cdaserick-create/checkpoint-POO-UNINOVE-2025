public abstract class MensagemBase
{
    protected MensagemBase(string mensagem)
    {
        Mensagem = mensagem;
        DataEnvio = DateTime.Now;
    }

    public string Mensagem { get; }
    public DateTime DataEnvio { get; }
}