public class WhatsApp : ICanal
{
    public void EnviarMensagem(string numero, TextMessage mensagem)
    {
        Console.WriteLine($"Enviando mensagem de texto para o número {numero} no WhatsApp");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }

    public void EnviarMensagem(string numero, VideoMessage mensagem)
    {
        Console.WriteLine($"Enviando mensagem de vídeo para o número {numero} no WhatsApp");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Arquivo: {mensagem.Arquivo}, Formato: {mensagem.Formato}, Duração: {mensagem.Duracao}s");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }

    public void EnviarMensagem(string numero, MensagemFoto mensagem)
    {
        Console.WriteLine($"Enviando mensagem de foto para o número {numero} no WhatsApp");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Arquivo: {mensagem.Arquivo}, Formato: {mensagem.Formato}");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }

    public void EnviarMensagem(string numero, FileMessage mensagem)
    {
        Console.WriteLine($"Enviando mensagem de arquivo para o número {numero} no WhatsApp");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Arquivo: {mensagem.Arquivo}, Formato: {mensagem.Formato}");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }
}