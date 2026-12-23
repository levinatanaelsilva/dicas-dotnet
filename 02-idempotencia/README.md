# 02. Idempotência em retry

Data: 23/12/2026

Quando uma operação falha no meio do caminho, tentar de novo é natural. O problema é que a primeira tentativa pode ter funcionado, mesmo sem a resposta chegar. Sem cuidado, o retry cobra duas vezes, cria dois pedidos ou envia duas mensagens.

A chave de idempotência resolve isso. Cada tentativa da mesma operação carrega a mesma chave, gerada uma única vez para aquela intenção.

O fluxo é simples:

1. Chegou uma requisição com uma chave.
2. Se a chave já foi processada, devolve o resultado salvo, sem executar de novo.
3. Se a chave ainda não existe, processa uma vez e guarda o resultado ligado à chave.

Assim, repetir a chamada quantas vezes for preciso produz o mesmo efeito de chamar uma vez só. O retry continua seguro e o efeito colateral acontece uma única vez.

Veja o exemplo em `Program.cs`, nesta mesma pasta.
