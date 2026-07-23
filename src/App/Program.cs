using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Net;
using System.Net.Mail; 
using System.Net.Http;
using System.Threading.Tasks;

// Getting args from terminal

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

// Reading config file from json

using FileStream openStream = File.OpenRead("config.json");
AppConfig? config = await JsonSerializer.DeserializeAsync<AppConfig>(openStream);

// HTTP client configuration

string url = $"https://brapi.dev/api/v2/stocks/quote?symbols={symbol}";

using HttpClient client = new HttpClient();
client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.token}");

// Email configuration

EmailService emailService = new EmailService(config.smtp, config.destination);

// Main loop

int stockState = 0; // stockState : 0 - idle, 1 - buy, 2 - sell
float lastPrice = 0;

while(true){
    try {
        string response = await client.GetStringAsync(url);

        StockRequestResponse parsed = JsonSerializer.Deserialize<StockRequestResponse>(response);

        float price = parsed.results[0].data.regularMarketPrice;
        
        if(price != lastPrice){
            Console.WriteLine($"Preço: R${price}");
        }

        lastPrice = price;

        if(price > sellPrice){
            if(stockState != 2){
                Console.WriteLine($"Preço acima de R${sellPrice}. Venda!");
                emailService.send($"Alerta de venda de {symbol}", $"Valor da cotação (R${price}) acima do valor de venda (R${sellPrice}). Recomenda-se a venda");
                stockState = 2;
            }
        }
        else if(price < buyPrice){
            if(stockState != 1){
                Console.WriteLine($"Preço abaixo de R${buyPrice}. Compre!");
                emailService.send($"Alerta de compra de {symbol}", $"Valor da cotação (R${price}) abaixo do valor de compra (R${buyPrice}). Recomenda-se a compra.");
                stockState = 1;
            }
        }
        else{
            if(stockState != 0){
                Console.WriteLine($"Preço regular (R${price}). Aguarde!");
                emailService.send($"{symbol} com preço regular", $"Valor da cotação (R${price}) em valor regular. Aguarde.");
                stockState = 0;
            }
        }
    }
    catch (HttpRequestException ex) when (ex is { StatusCode: HttpStatusCode.NotFound }){
        Console.WriteLine("Ativo não encontrado. Por favor, verifique a linha de entrada.");
        return;
    }
    catch (Exception ex){
        Console.WriteLine($"Erro ao consultar a API: {ex.Message}");
        return;
    }

    await Task.Delay(config.delay);
}