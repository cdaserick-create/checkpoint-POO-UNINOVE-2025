Console.WriteLine("Para qual canal você quer enviar mensagem?");
Console.WriteLine("1. WhatsApp");
Console.WriteLine("2. Telegram");
Console.WriteLine("3. Instagram");
Console.WriteLine("4. Facebook");

int canal = 0;
string? resposta = Console.ReadLine();
if (!int.TryParse(resposta, out canal))
{
    Console.WriteLine("Opção inválida");
    return;
}

Console.WriteLine("\nQual tipo de mensagem você quer enviar?");
Console.WriteLine("1. Texto");
Console.WriteLine("2. Vídeo");
Console.WriteLine("3. Foto");
Console.WriteLine("4. Arquivo");

int tipoMensagem = 0;
string? respostaTipo = Console.ReadLine();
if (!int.TryParse(respostaTipo, out tipoMensagem) || tipoMensagem < 1 || tipoMensagem > 4)
{
    Console.WriteLine("Opção inválida");
    return;
}

MensagemBase? mensagem = null;

switch (tipoMensagem)
{
    case 1:
        Console.Write("Digite a mensagem de texto: ");
        string? texto = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(texto))
        {
            Console.WriteLine("Mensagem não pode ser vazia!");
            return;
        }
        mensagem = new TextMessage(texto);
        break;
    case 2:
        Console.Write("Digite a mensagem: ");
        string? msgVideo = Console.ReadLine();
        Console.Write("Digite o nome do arquivo: ");
        string? arquivoVideo = Console.ReadLine();
        Console.Write("Digite o formato (ex: MP4): ");
        string? formatoVideo = Console.ReadLine();
        Console.Write("Digite a duração em segundos: ");
        string? duracaoStr = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(msgVideo) || string.IsNullOrWhiteSpace(arquivoVideo) || 
            string.IsNullOrWhiteSpace(formatoVideo) || !int.TryParse(duracaoStr, out int duracao))
        {
            Console.WriteLine("Dados inválidos!");
            return;
        }
        VideoMessage video = new VideoMessage(msgVideo);
        video.Arquivo = arquivoVideo;
        video.Formato = formatoVideo;
        video.Duracao = duracao;
        mensagem = video;
        break;
    case 3:
        Console.Write("Digite a mensagem: ");
        string? msgFoto = Console.ReadLine();
        Console.Write("Digite o nome do arquivo: ");
        string? arquivoFoto = Console.ReadLine();
        Console.Write("Digite o formato (ex: JPG): ");
        string? formatoFoto = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(msgFoto) || string.IsNullOrWhiteSpace(arquivoFoto) || 
            string.IsNullOrWhiteSpace(formatoFoto))
        {
            Console.WriteLine("Dados inválidos!");
            return;
        }
        MensagemFoto foto = new MensagemFoto(msgFoto);
        foto.Arquivo = arquivoFoto;
        foto.Formato = formatoFoto;
        mensagem = foto;
        break;
    case 4:
        Console.Write("Digite a mensagem: ");
        string? msgArquivo = Console.ReadLine();
        Console.Write("Digite o nome do arquivo: ");
        string? arquivo = Console.ReadLine();
        Console.Write("Digite o formato (ex: PDF): ");
        string? formatoArquivo = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(msgArquivo) || string.IsNullOrWhiteSpace(arquivo) || 
            string.IsNullOrWhiteSpace(formatoArquivo))
        {
            Console.WriteLine("Dados inválidos!");
            return;
        }
        FileMessage arquivoMsg = new FileMessage(msgArquivo);
        arquivoMsg.Arquivo = arquivo;
        arquivoMsg.Formato = formatoArquivo;
        mensagem = arquivoMsg;
        break;
}

string destinatario = "";
switch (canal)
{
    case 1:
        Console.Write("\nDigite o número de telefone: ");
        destinatario = Console.ReadLine() ?? "";
        break;
    case 2:
        Console.Write("\nDigite o número de telefone ou usuário: ");
        destinatario = Console.ReadLine() ?? "";
        break;
    case 3:
        Console.Write("\nDigite o usuário: ");
        destinatario = Console.ReadLine() ?? "";
        break;
    case 4:
        Console.Write("\nDigite o usuário: ");
        destinatario = Console.ReadLine() ?? "";
        break;
}

switch (canal)
{
    case 1:
        var whats = new WhatsApp();
        Console.WriteLine("\n=== WhatsApp ===");
        if (mensagem is TextMessage txt)
            whats.EnviarMensagem(destinatario, txt);
        else if (mensagem is VideoMessage vid)
            whats.EnviarMensagem(destinatario, vid);
        else if (mensagem is MensagemFoto foto)
            whats.EnviarMensagem(destinatario, foto);
        else if (mensagem is FileMessage arquivo)
            whats.EnviarMensagem(destinatario, arquivo);
        break;

    case 2:
        var telegram = new Telegram();
        Console.WriteLine("\n=== Telegram ===");
        if (mensagem is TextMessage txt2)
            telegram.EnviarMensagem(destinatario, txt2);
        else if (mensagem is VideoMessage vid2)
            telegram.EnviarMensagem(destinatario, vid2);
        else if (mensagem is MensagemFoto foto2)
            telegram.EnviarMensagem(destinatario, foto2);
        else if (mensagem is FileMessage arquivo2)
            telegram.EnviarMensagem(destinatario, arquivo2);
        break;

    case 3:
        var instagram = new Instagram();
        Console.WriteLine("\n=== Instagram ===");
        if (mensagem is TextMessage txt4)
            instagram.EnviarMensagem(destinatario, txt4);
        else if (mensagem is VideoMessage vid3)
            instagram.EnviarMensagem(destinatario, vid3);
        else if (mensagem is MensagemFoto foto3)
            instagram.EnviarMensagem(destinatario, foto3);
        else if (mensagem is FileMessage arquivo3)
            instagram.EnviarMensagem(destinatario, arquivo3);
        break;

    case 4:
        var facebook = new Facebook();
        Console.WriteLine("\n=== Facebook ===");
        if (mensagem is TextMessage txt5)
            facebook.EnviarMensagem(destinatario, txt5);
        else if (mensagem is VideoMessage vid4)
            facebook.EnviarMensagem(destinatario, vid4);
        else if (mensagem is MensagemFoto foto4)
            facebook.EnviarMensagem(destinatario, foto4);
        else if (mensagem is FileMessage arquivo4)
            facebook.EnviarMensagem(destinatario, arquivo4);
        break;

    default:
        Console.WriteLine("Canal inválido");
        break;
}


