![ShouldISellOrShouldIBuy](img/banner.png)

<p align="center">
<img src="https://img.shields.io/badge/.NET-10.0.302-brightgreen?labelColor=red&color=gray"/>
<img src="https://img.shields.io/badge/C%23-Language-brightgreen?labelColor=blue&color=gray"/>
<img src="https://img.shields.io/badge/Windows-11.0-brightgreen?labelColor=yellow&color=grey"/>
<img src="https://img.shields.io/badge/Completed-Status-brightgreen?labelColor=darkgreen&color=grey"/>
</p>

# 💻 EXECUÇÃO E COMPILAÇÃO

## Execução

Para executar o programa, há o arquivo executável `ShouldISellOrShouldIBuy.exe` disponível no diretório raiz do projeto. No terminal, execute:

```
> ./ShouldISellOrShouldIBuy.exe [Ativo] [Preço de venda] [Preço de compra]
```

Exemplo:

```
> ./ShouldISellOrShouldIBuy.exe PETR4 22.67 22.59
```

## Compilação

Para compilar o código, é necessário instalar o _.NET SDK_. Ele pode ser obtido através do site oficial https://dotnet.microsoft.com/download. **A versão utilizada neste projeto é SDK 10.0.302**.

Também é preciso instalar _make_, seguindo os passos descritos em: https://stackoverflow.com/questions/32127524/how-can-i-install-and-use-make-in-windows.

> [!IMPORTANT]
> O programa foi criado, testado e executado no Windows 11.

Com os pré-requisitos instalados, o comando mínimo para a criação do executável é:

```
> make build-exe
```

Um executável será gerado na pasta raíz e estará disponível para ser executável.

# ⚙️ COMO FUNCIONA O CÓDIGO?

### 1. Leitura da linha de entrada do terminal

O primeiro bloco de código é responsável por **obter a linha de entrada do terminal**, tratando entradas que podem ser problemáticas.

```
if(args.Length != 3){
    Console.WriteLine("Entrada incorreta. Exemplo de entrada:");
    Console.WriteLine("> ./ShouldISellOrShouldIBuy.exe \'Ativo\' \'Preço de venda\' \'Preço de compra\'");
    Console.WriteLine("> ./ShouldISellOrShouldIBuy.exe PETR4 22.67 22.59");
    return;
}

string symbol = args[0];

float sellPrice;
if(!float.TryParse(args[1], CultureInfo.InvariantCulture, out sellPrice)){
    Console.WriteLine("Problema de formato do valor de venda.");
    return;
}

float buyPrice;
if(!float.TryParse(args[2], CultureInfo.InvariantCulture, out buyPrice)){
    Console.WriteLine("Problema de formato do valor de compra.");
    return;
}
```

### 2. Leitura do arquivo de configurações

Em seguida, um arquivo JSON de configurações é lido:

```
using FileStream openStream = File.OpenRead("config.json");
AppConfig? config = await JsonSerializer.DeserializeAsync<AppConfig>(openStream);
```

obtendo as seguintes informações:

```
public class AppConfig {
    public string destination { get; set; } = "";
    public EmailConfig smtp { get; set; } = new EmailConfig();
    public string token { get; set; } = "";
    public int delay { get; set; } = 5000;
}

public class EmailConfig {
    public string server { get; set; } = "";
    public int port { get; set; }
    public string user { get; set; } = "";
    public string password { get; set; } = "";
    public bool ssl { get; set; }
}
```

### 3. Configuração do cliente HTTP para leitura da API

A API escolhida é da BRAPI. Os endpoints são protegidos e, por isso, precisam de um token de acesso. A documentação para o uso da API está disponível em: https://brapi.dev/docs.

> [!NOTE]
> A fim de facilitar o teste, um token particular está configurado em `config.json`.

```
string url = $"https://brapi.dev/api/v2/stocks/quote?symbols={symbol}";

using HttpClient client = new HttpClient();
client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.token}");
```

### 4. Configuração e uso do serviço de email

Um serviço foi desenvolvido para enviar emails de um remetente para um destinatário. As informações do servidor, remetente e destinatário se encontram em `config.json`.

O serviço, além da configuração inicial dos objetos da classe, apresenta uma função de envio de mensagens:

```
public void send(string subject, string body){
    try{
        using MailMessage email = new MailMessage(from, to);
        email.Subject = subject;
        email.Body = body;
        smtpClient.Send(email);
    }
    catch(Exception e){
        Console.WriteLine($"Exception: não foi possível enviar o email: {e.Message}");
    }
}
```

> [!NOTE]
> O email escolhido para o envio foi o *shaolinpigkiller9@gmail.com*. No Gmail, especificamente, foi necessário configurar a conta para permitir o envio automático. Um tutorial rápido pode ser encontrado em https://medium.com/@josewebdev/gmail-email-service-setup-for-code-based-email-sending-8b77d7c0a3c0.

### 5. O loop principal

O loop principal obtém os dados vindos da API e verifica se o valor do ativo está maior que o preço de venda ou menor que o preço de compra. Um delay é configurado (também em `config.json`) para realizar o loop a cada 5 segundos.

```
while(true){
    try{
        string response = await client.GetStringAsync(url);

        StockRequestResponse parsed = JsonSerializer.Deserialize<StockRequestResponse>(response);

        float price = parsed.results[0].data.regularMarketPrice;

        if(price > sellPrice){
            emailService.send($"Alerta de venda de {symbol}", $"Valor da cotação (R${price}) acima do valor de venda (R${sellPrice}). Recomenda-se a venda");

        }
        else if(price < buyPrice){
            emailService.send($"Alerta de compra de {symbol}", $"Valor da cotação (R${price}) abaixo do valor de compra (R${buyPrice}). Recomenda-se a compra.");
        }
        else{
            emailService.send($"{symbol} com preço regular", $"Valor da cotação (R${price}) em valor regular. Aguarde.");
        }
    }
    catch (Exception ex){
        Console.WriteLine($"Erro ao consultar a API: {ex.Message}");
        return;
    }

    await Task.Delay(config.delay);
}
```

# 🤖 SOBRE O USO DE I.A.

Sobre o uso de Inteligência Artificial, alguns pontos são importantes de indicar:

1. O código foi escrito em C# com .NET, **pela primeira vez pelo desenvolvidor**. Dado o _deadline_ para a execução do projeto, o uso da I.A. para aprender a linguagem foi essencial. Dessa forma, a instalação necessária, a estrutura da linguagem, a definição de classes etc. segue uma padrão ensinado de forma mista, pela I.A. e por fóruns pesquisados.

2. A fim de otimizar o tempo de desenvolvimento do projeto, **todo o _Makefile_ foi desenvolvido por I.A.**, visto que não era parte comprometedora do projeto.

3. A I.A. foi usada, principalmente, como **ferramenta de aprendizado**. O desenvolvimento lógico foi realizado diretamente pelo desenvolvedor.

4. O banner do projeto foi feito com I.A. xD

# 🔗 REFERÊNCIAS

**1. Leitura de APIs com C#**: https://learn.microsoft.com/pt-br/aspnet/web-api/overview/advanced/calling-a-web-api-from-a-net-client;

**2. Deserialização de arquivos JSON com C#**: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/deserialization;

**3. Documentação do HTTP client**: https://learn.microsoft.com/pt-br/dotnet/fundamentals/networking/http/httpclient;

**4. Envio de emails com C#**: https://mailtrap.io/blog/csharp-send-email/;

**5. Configuração do Gmail para envio de mensagens automáticas**: https://medium.com/@josewebdev/gmail-email-service-setup-for-code-based-email-sending-8b77d7c0a3c0;

**6. Instalação do .NET**: https://dotnet.microsoft.com/download;

**7. Fórum orientando a instalação do make**: https://stackoverflow.com/questions/32127524/how-can-i-install-and-use-make-in-windows;

---

<div>
    <p align="center">
        <img width=500 src="img/footer.gif">
    </p>
    <p align="center">
        <span>by: Hugo Nakamura :)</span>
    </p>
</div>
