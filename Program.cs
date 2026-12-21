var pedido = new Pedido(new Cliente("Maria"));
var nome = pedido?.Cliente?.Nome ?? "Sem nome";
Console.WriteLine(nome);

Pedido? pedidoVazio = null;
var nomeVazio = pedidoVazio?.Cliente?.Nome ?? "Sem nome";
Console.WriteLine(nomeVazio);

record Cliente(string Nome);
record Pedido(Cliente? Cliente);
