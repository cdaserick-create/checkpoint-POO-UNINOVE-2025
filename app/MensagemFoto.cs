public class MediaMessage : MensagemBase
{
    public string? Arquivo { get; set; }
    public string? Formato { get; set; }
    
    public MediaMessage(string mensagem) : base(mensagem) { }
    
    public MediaMessage(string mensagem, string arquivo, string formato) : base(mensagem)
    {
        Arquivo = arquivo;
        Formato = formato;
    }
}

public class VideoMessage : MediaMessage
{
    public int Duracao { get; set; }
    
    public VideoMessage(string mensagem) : base(mensagem) { }
    
    public VideoMessage(string mensagem, string arquivo, string formato, int duracao) 
        : base(mensagem, arquivo, formato)
    {
        Duracao = duracao;
    }
}

public class MensagemFoto : MediaMessage
{
    public MensagemFoto(string mensagem) : base(mensagem) { }
    
    public MensagemFoto(string mensagem, string arquivo, string formato) 
        : base(mensagem, arquivo, formato) { }
}

public class FileMessage : MediaMessage
{
    public FileMessage(string mensagem) : base(mensagem) { }
    
    public FileMessage(string mensagem, string arquivo, string formato) 
        : base(mensagem, arquivo, formato) { }
}
