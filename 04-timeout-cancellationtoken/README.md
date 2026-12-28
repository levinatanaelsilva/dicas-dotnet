# Timeout com CancellationToken

Chamada HTTP sem timeout é armadilha clássica de integração. Se o serviço do outro lado travar, sua aplicação fica esperando junto e a fila só cresce.

Com `CancellationTokenSource`, você define um limite claro por chamada: passou de 5 segundos, cancela e trata o erro.

## Exemplo

```csharp
using var httpClient = new HttpClient();
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

try
{
    var resposta = await httpClient.GetStringAsync(
        "https://api.exemplo.com/dados", cts.Token);
    Console.WriteLine(resposta);
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    Console.WriteLine("A chamada demorou mais de 5 segundos e foi cancelada.");
}
```

O `catch` de `OperationCanceledException` é onde você decide o que fazer: registrar o erro, tentar de novo ou devolver uma resposta amigável para quem chamou.

## Bônus: token da requisição

O mesmo token pode vir da requisição do usuário. No ASP.NET Core, basta receber um `CancellationToken` na action e combiná-lo com o seu timeout. Se o usuário desistir, você para de gastar recurso à toa.

```csharp
using var cts = CancellationTokenSource.CreateLinkedTokenSource(tokenDaRequisicao);
cts.CancelAfter(TimeSpan.FromSeconds(5));

var resposta = await httpClient.GetStringAsync(
    "https://api.exemplo.com/dados", cts.Token);
```

Veja o exemplo completo e compilável em [Program.cs](Program.cs).
