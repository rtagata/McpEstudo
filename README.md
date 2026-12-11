# McpEstudo

Meu servidor MCP em C# / .NET 10, feito para estudar o Model Context Protocol do básico ao intermediário.

## Tecnologias

- C# / .NET 10
- JetBrains Rider
- ModelContextProtocol, SDK oficial de MCP para C#
- Microsoft.Extensions.Hosting, com injeção de dependência
- xUnit, para testes automatizados
- MCP Inspector e GitHub Copilot, para testar

Tudo grátis e local, sem API paga.

## Estrutura

- `McpEstudo` - servidor MCP, transporte stdio
- `McpEstudo.Tests` - testes automatizados com xUnit
- `McpEstudo.Cliente` - cliente MCP em C# que conecta no servidor

## Ferramentas

- `somar` - soma dois números de -1000 a 1000, com validação
- `dividir` - divide dois números, barrando divisão por zero
- `obter_hora_atual` - data e hora do computador do servidor

## Recursos

- `estudo://info-servidor` - informações do servidor
- `estudo://hora-atual` - data e hora atual

## Prompts

- `explicar-codigo` - explica um trecho de código passo a passo
- `revisar-codigo` - revisa um trecho de código procurando bugs

## Como rodar

Compilar:

    dotnet build

Testar com o Inspector:

    npx -y @modelcontextprotocol/inspector dotnet "C:\Users\user\cSharp\McpEstudo\McpEstudo\bin\Debug\net10.0\McpEstudo.dll"

Rodar os testes:

    dotnet test

Rodar o cliente em C#:

    dotnet run --project McpEstudo.Cliente

## O que já foi feito

- Básico: primeiro servidor MCP, ferramentas, Inspector, Copilot e GitHub
- Intermediário: organização do projeto, validação, injeção de dependência, recursos, prompts, testes com xUnit e cliente em C#

## Próximo passo

Avançado: servidor HTTP com ASP.NET Core, autenticação, banco de dados e Docker.