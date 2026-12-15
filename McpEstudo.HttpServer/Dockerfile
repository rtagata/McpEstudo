# ============================================================
# PASSO 8 - DOCKER
# Estagio 1 compila com o SDK, estagio 2 roda so com o
# runtime ASP.NET Core, imagem final leve e sem codigo-fonte.
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY McpEstudo.HttpServer/McpEstudo.HttpServer.csproj McpEstudo.HttpServer/
RUN dotnet restore McpEstudo.HttpServer/McpEstudo.HttpServer.csproj
COPY McpEstudo.HttpServer/ McpEstudo.HttpServer/
RUN dotnet publish McpEstudo.HttpServer/McpEstudo.HttpServer.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5100
EXPOSE 5100
ENTRYPOINT ["dotnet", "McpEstudo.HttpServer.dll"]