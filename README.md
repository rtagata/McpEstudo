# McpEstudo

Estudo do Model Context Protocol (MCP) em C# / .NET 10, do básico ao avançado. Parte da trilha de aplicações profissionais de LLM. Tudo grátis e local, sem API paga.

## Tecnologias

- C# / .NET 10
- JetBrains Rider
- ModelContextProtocol, SDK oficial de MCP para C#
- ASP.NET Core, para o servidor HTTP do avançado
- Entity Framework Core com SQLite, para persistência
- Microsoft.Extensions.Hosting, com injeção de dependência
- xUnit, para testes unitários e de integração
- Docker e Docker Compose
- MCP Inspector e GitHub Copilot, para testar

## Estrutura

- `McpEstudo` - servidor MCP stdio, básico e intermediário
- `McpEstudo.Tests` - testes unitários com xUnit
- `McpEstudo.Cliente` - cliente MCP em C# conectando no servidor stdio
- `McpEstudo.HttpServer` - servidor MCP HTTP com ASP.NET Core, avançado
- `McpEstudo.ClienteHttp` - cliente MCP em C# conectando via HTTP
- `McpEstudo.HttpServer.Tests` - testes de integração do servidor HTTP
- `docker-compose.yml` - sobe o servidor HTTP em container

## O que é cada passo

### Básico

O objetivo do básico é entender o que é um servidor MCP e colocar o primeiro no ar. MCP é o protocolo que permite a um modelo de IA chamar ferramentas do seu sistema de forma padronizada, em vez de cada integração ser inventada do zero.

1. **Primeiro servidor stdio** - O servidor roda como processo local e conversa com o cliente pela entrada e saída padrão. É o modelo de ferramenta pessoal, iniciado pelo próprio cliente, como o Copilot no Rider.
2. **Primeiras ferramentas** - `somar` e `obter_hora_atual` mostram o conceito central do MCP: um método C# vira ferramenta que o modelo pode chamar, com nome, descrição e parâmetros tipados.
3. **Teste no MCP Inspector** - Antes de ligar num cliente de verdade, o Inspector permite listar ferramentas e chamar uma por uma, vendo pedido e resposta do protocolo.
4. **Integração com GitHub Copilot no Rider** - O servidor é cadastrado no `mcp.json` do Copilot, que passa a enxergar as ferramentas e pede aprovação antes de executar. É o uso real: a IA chamando código seu dentro do editor.
5. **Publicação no GitHub** - Projeto versionado com `.gitignore` barrando `bin` e `obj`, primeiro commit e push.

### Intermediário

O objetivo do intermediário é sair do exemplo solto e organizar o servidor como projeto profissional, com validação, dependências, os outros dois tipos de recurso do MCP, testes e cliente próprio.

1. **Organização do projeto** - Ferramentas saem do `Program.cs` e vão para `Tools/FerramentasEstudo.cs`. O `Program.cs` fica só com a inicialização do servidor. Código de estudo também precisa ser legível.
2. **Validação, o primeiro guardrail** - `somar` passa a aceitar só valores entre -1000 e 1000 e nasce `dividir`, barrando divisão por zero. Ferramenta chamada por IA nunca pode confiar no parâmetro que recebeu: validar entrada é responsabilidade do servidor.
3. **Injeção de dependência** - `HoraService` é registrado no container e injetado no construtor das ferramentas, igual numa API ASP.NET Core. Ferramenta MCP é classe normal do seu sistema, com os mesmos padrões.
4. **Recursos MCP** - Além de ferramentas, que são ações, o servidor oferece recursos, que são dados somente leitura identificados por URI: `estudo://info-servidor` e `estudo://hora-atual`. Ferramenta faz, recurso informa.
5. **Prompts MCP** - O terceiro tipo do protocolo: modelos de instrução prontos que o usuário escolhe, `explicar-codigo` e `revisar-codigo`. Ferramenta é chamada pelo modelo, recurso é contexto, prompt é escolhido pela pessoa.
6. **Testes com xUnit** - Soma válida, soma fora do limite, divisão válida, divisão por zero e hora atual cobertos por teste automatizado. Ferramenta que IA chama precisa do mesmo rigor de qualquer código de produção.
7. **Cliente MCP em C#** - Um programa próprio conecta no servidor, lista as ferramentas e chama `somar(10, 20)`, sem depender de Copilot nem Inspector. É assim que uma aplicação usa MCP por dentro.
8. **Fechamento e publicação** - README, commit e push do intermediário completo.

### Avançado

O objetivo do avançado é levar o servidor para a rede como serviço profissional: HTTP, autenticação, autorização, banco de dados, observabilidade, resiliência, Docker e testes de integração. É o mesmo servidor MCP, agora com tudo que um sistema de verdade exige em volta.

1. **Servidor HTTP com ASP.NET Core** - O servidor sai do stdio, que só serve processo local, e passa a escutar em `http://localhost:5100/mcp`, transporte Streamable HTTP. Agora qualquer cliente na rede alcança o servidor, como numa API normal. Testado no MCP Inspector cadastrando o servidor `mcp-http-estudo`.
2. **Cliente C# via HTTP** - O cliente conecta pela rede, lista as ferramentas e chama `somar` e `obter_hora_atual`. Prova que servidor e cliente são programas independentes conversando pelo protocolo, sem compartilhar processo nem pasta.
3. **Autenticação por chave de API** - Servidor na rede sem autenticação é porta aberta. O cliente passa a mandar `Authorization: Bearer <chave>` e quem não tem chave, ou tem chave errada, recebe 401 antes de encostar em qualquer ferramenta.
4. **Autorização por ferramenta** - Autenticar diz quem você é, autorizar diz o que você pode. Do jeito profissional do ASP.NET Core: `AuthenticationHandler` oficial monta o usuário com claims de papel, política `SomenteAdmin` decide o acesso e `IAuthorizationService` responde, sem `if` de papel espalhado pelo código. Papel `leitura` consulta hora e lista notas, papel `admin` soma, divide e grava.
5. **Banco SQLite com EF Core** - Ferramenta profissional mexe em dado de verdade. `registrar_nota` grava no SQLite via EF Core e `listar_notas` lê de volta, com a nota sobrevivendo a reiniciar o servidor. Pacote fixado na linha 10 para o projeto `net10.0`.
6. **Logging e observabilidade** - Logging estruturado com `ILogger`, registrando ferramenta chamada e papel, aviso em acesso negado e id da nota gravada, nunca o conteúdo da nota. Endpoint `/saude` com Health Checks oficial responde `Healthy`, para monitoramento saber se o serviço está vivo sem chamar ferramenta.
7. **Resiliência, timeout e cancelamento** - Cliente com limite de 2 segundos chama `operacao_lenta` de 10 segundos, desiste por timeout e cancela a chamada. O servidor recebe o cancelamento pelo `CancellationToken`, para de trabalhar à toa, registra o aviso e continua vivo respondendo a próxima chamada. Retry só em operação idempotente, para não gravar a mesma nota duas vezes.
8. **Docker** - Dockerfile em dois estágios, compila com a imagem do SDK e roda só com a imagem leve do runtime ASP.NET Core, sem código-fonte na caixa final. Docker Compose expõe a porta 5100, injeta a chave por variável de ambiente e guarda o SQLite em volume, para o dado sobreviver ao container descartável. Connection string por configuração: local aponta para a pasta do projeto, no container para o volume.
9. **Testes de integração** - `WebApplicationFactory` sobe o servidor inteiro em memória, com banco temporário, e um cliente MCP de verdade testa de fora: `/saude` aberto e saudável, `/mcp` sem chave retornando 401, admin listando ferramentas e somando, leitura barrada ao gravar nota e admin gravando e listando. É a rede de segurança que acusa na hora se autenticação ou política quebrarem.
10. **Fechamento e publicação** - Este README explicando cada passo, conferência do `.gitignore` e do que entra no commit, e publicação do avançado completo no GitHub.

## Ferramentas do servidor HTTP

- `somar` - soma dois números de -1000 a 1000, só admin
- `dividir` - divide dois números, barrando divisão por zero, só admin
- `obter_hora_atual` - data e hora do servidor, qualquer autenticado
- `registrar_nota` - grava uma nota no SQLite, só admin
- `listar_notas` - lista as notas gravadas, qualquer autenticado
- `operacao_lenta` - simula operação demorada respeitando cancelamento, para o teste de timeout

As chaves `estudo-segredo-123` (admin) e `chave-leitura-123` (leitura) são chaves de estudo local, para rodar na própria máquina. Em produção, chave vem de variável de ambiente ou cofre de segredos, nunca do código.

## Como rodar

Servidor stdio com o Inspector:

    npx -y @modelcontextprotocol/inspector dotnet "C:\Users\user\cSharp\McpEstudo\McpEstudo\bin\Debug\net10.0\McpEstudo.dll"

Servidor HTTP local e cliente:

    dotnet run --project McpEstudo.HttpServer --urls http://localhost:5100
    dotnet run --project McpEstudo.ClienteHttp

Servidor HTTP em Docker:

    docker compose up --build

Saúde do servidor HTTP:

    Invoke-RestMethod http://localhost:5100/saude

Testes unitários e de integração:

    dotnet test

## Próximo tema da trilha

Embeddings e banco vetorial, depois RAG.