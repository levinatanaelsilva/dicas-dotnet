# HttpClientFactory com cliente tipado

Criar um HttpClient novo a cada chamada parece inofensivo, até a carga subir.

Descartar o cliente toda vez pode prender sockets em espera e derrubar chamadas que deveriam passar. Com AddHttpClient, o IHttpClientFactory cuida do ciclo de vida dos handlers, reaproveita conexões e ainda acompanha mudança de DNS.

Na prática: registre um cliente tipado, injete o HttpClient e configure endereço base e timeout em um lugar só.

Veja o exemplo em `Exemplo.cs`.
