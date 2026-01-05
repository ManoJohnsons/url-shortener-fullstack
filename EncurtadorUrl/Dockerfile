# Estágio 1: Build
# Usamos uma imagem cheia de ferramentas do .NET SDK para compilar o código
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copia os arquivos de projeto e restaura as dependências
COPY *.csproj ./
RUN dotnet restore

# Copia todo o resto do código e compila a versão final (Release)
COPY . ./
RUN dotnet publish "EncurtadorUrl.csproj" -c Release -o out

# Estágio 2: Runtime
# Usamos uma imagem leve, só com o necessário para RODAR (sem compiladores)
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/out .

# Expõe a porta que a aplicação usa dentro do container
EXPOSE 8080

# Comando para iniciar o app
ENTRYPOINT [ "dotnet", "EncurtadorUrl.dll" ]