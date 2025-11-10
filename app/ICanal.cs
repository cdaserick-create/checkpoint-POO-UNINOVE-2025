public interface ICanal
{
    void EnviarMensagem(string destinatario, TextMessage mensagem);
    void EnviarMensagem(string destinatario, VideoMessage mensagem);
    void EnviarMensagem(string destinatario, MensagemFoto mensagem);
    void EnviarMensagem(string destinatario, FileMessage mensagem);
}

