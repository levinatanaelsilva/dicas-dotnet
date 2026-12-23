using System;
using System.Collections.Generic;

class Program
{
    // Guarda o resultado de cada chave já processada.
    // Em produção, isso viveria em um banco de dados.
    static readonly Dictionary<string, string> Resultados = new();

    static string ProcessarPagamento(string chaveIdempotencia, decimal valor)
    {
        // Retry com a mesma chave: devolve o resultado salvo.
        if (Resultados.TryGetValue(chaveIdempotencia, out var salvo))
            return salvo;

        // Primeira vez: processa uma vez e guarda ligado à chave.
        var resultado = $"Pagamento de {valor:C} confirmado.";
        Resultados[chaveIdempotencia] = resultado;
        return resultado;
    }

    static void Main()
    {
        // A chave nasce uma vez para esta intenção de pagamento.
        var chave = Guid.NewGuid().ToString();

        Console.WriteLine(ProcessarPagamento(chave, 99.90m));

        // A resposta se perdeu e o cliente tentou de novo,
        // carregando a mesma chave da primeira tentativa.
        Console.WriteLine(ProcessarPagamento(chave, 99.90m));

        // Saída: a mesma confirmação nas duas vezes,
        // com o pagamento processado uma vez só.
    }
}
