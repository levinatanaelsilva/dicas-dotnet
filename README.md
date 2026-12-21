# Null check em uma linha

Antes:

```csharp
if (pedido != null && pedido.Cliente != null)
{
    var nome = pedido.Cliente.Nome;
}
```

Depois, com ?. e ??:

```csharp
var nome = pedido?.Cliente?.Nome ?? "Sem nome";
```

Pequenas simplificações assim deixam o código mais limpo e fácil de manter.
