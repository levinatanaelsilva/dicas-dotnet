// Timeout com CancellationToken
// Chamada HTTP sem timeout pode travar sua aplicação esperando o outro lado.
// Aqui o limite é claro: passou de 5 segundos, cancela e trata o erro.

using var httpClient = new HttpClient();

// Bônus: no ASP.NET Core, esse token viria da requisição do usuário,
// recebido como parâmetro CancellationToken na action.
// Se ele desistir, a chamada para junto e você não gasta recurso à toa.
using var tokenDaRequisicao = new CancellationTokenSource();

using var cts = CancellationTokenSource.CreateLinkedTokenSource(tokenDaRequisicao.Token);
cts.CancelAfter(TimeSpan.FromSeconds(5));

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
