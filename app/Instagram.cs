public class Instagram : ICanal
{
    public void EnviarMensagem(string usuario, TextMessage mensagem)
    {
        Console.WriteLine($"Enviando mensagem de texto para o usuário {usuario} no Instagram");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }

    public void EnviarMensagem(string usuario, VideoMessage mensagem)
    {
        Console.WriteLine($"Enviando mensagem de vídeo para o usuário {usuario} no Instagram");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Arquivo: {mensagem.Arquivo}, Formato: {mensagem.Formato}, Duração: {mensagem.Duracao}s");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }

    public void EnviarMensagem(string usuario, MensagemFoto mensagem)
    {
        Console.WriteLine($"Enviando mensagem de foto para o usuário {usuario} no Instagram");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Arquivo: {mensagem.Arquivo}, Formato: {mensagem.Formato}");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }

    public void EnviarMensagem(string usuario, FileMessage mensagem)
    {
        Console.WriteLine($"Enviando mensagem de arquivo para o usuário {usuario} no Instagram");
        Console.WriteLine($"Mensagem: {mensagem.Mensagem}");
        Console.WriteLine($"Arquivo: {mensagem.Arquivo}, Formato: {mensagem.Formato}");
        Console.WriteLine($"Data de envio: {mensagem.DataEnvio}");
    }
}

