# ===== Build stage =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copie apenas o csproj para cache de restore (ajuste caminhos se precisarem)
COPY CoreFiscal.Api/CoreFiscal.Api.csproj CoreFiscal.Api/
RUN dotnet restore CoreFiscal.Api/CoreFiscal.Api.csproj

# copie o restante do código
COPY . .

# publique (gera saída em /app/publish)
RUN dotnet publish CoreFiscal.Api/CoreFiscal.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ===== Runtime stage =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# (opcional, mas útil para healthcheck no compose)
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# copie a saída publicada
COPY --from=build /app/publish .

# garanta que a API escute em todas interfaces na mesma porta usada no compose
ENV ASPNETCORE_URLS=http://0.0.0.0:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "CoreFiscal.Api.dll"]
