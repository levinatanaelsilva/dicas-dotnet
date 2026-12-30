// Consulta só de leitura: sem rastreamento, menos memória.
var produtos = await db.Produtos
    .AsNoTracking()
    .Where(p => p.Ativo)
    .OrderBy(p => p.Nome)
    .ToListAsync();

// Vai alterar? Deixe o rastreamento ligado.
var produto = await db.Produtos.FindAsync(id);
produto.Preco = novoPreco;
await db.SaveChangesAsync();
