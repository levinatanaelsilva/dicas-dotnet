# AsNoTracking em consulta só de leitura

Consulta que só lê dados não precisa rastrear mudanças.

No EF Core, `AsNoTracking()` avisa que aquelas entidades não vão ser alteradas. O resultado é menos memória e menos trabalho para o Change Tracker em listagens, relatórios e telas de consulta.

A regra prática é simples: vai só exibir ou exportar, use `AsNoTracking()`. Vai alterar e chamar `SaveChanges()`, deixe o rastreamento ligado.

Veja o exemplo em `Exemplo.cs`.
