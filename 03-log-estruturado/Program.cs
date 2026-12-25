using Microsoft.Extensions.Logging;

using var factory = LoggerFactory.Create(builder => builder.AddConsole());
var logger = factory.CreateLogger("Exemplo");

// Certo: placeholders nomeados viram campos pesquisáveis
var pedidoId = 12345;
var clienteId = 678;
logger.LogInformation("Pedido {PedidoId} criado para o cliente {ClienteId}", pedidoId, clienteId);

// Evite: concatenação vira texto solto, sem campo para filtrar
logger.LogInformation("Pedido " + pedidoId + " criado para o cliente " + clienteId);
