# Log estruturado com ILogger

Log concatenado vira texto solto. Com placeholders nomeados, cada valor vira um campo pesquisável no provedor de log.

```csharp
logger.LogInformation("Pedido {PedidoId} criado para o cliente {ClienteId}", pedido.Id, cliente.Id);
```

O PedidoId e o ClienteId ficam guardados como campos separados, prontos para filtrar e agrupar na investigação de um erro em produção.

Bônus: sem concatenação, a string não é montada quando o nível de log está desligado.

Veja o exemplo completo em Program.cs.
