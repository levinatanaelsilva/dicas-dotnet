// Registro: cliente tipado, endereço base e timeout em um lugar só.
builder.Services.AddHttpClient<ClientesApi>(client =>
{
    client.BaseAddress = new Uri("https://api.exemplo.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Uso: HttpClient injetado, sem new a cada chamada.
public class ClientesApi(HttpClient http)
{
    public async Task<string> ObterAsync(int id, CancellationToken ct)
    {
        using var resposta = await http.GetAsync($"clientes/{id}", ct);
        resposta.EnsureSuccessStatusCode();
        return await resposta.Content.ReadAsStringAsync(ct);
    }
}
