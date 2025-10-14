# ============================
# STAGE 1 — build/publish
# ============================
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copia csproj e restaura antes (cache melhor)
COPY IncluVisionAPI.csproj ./
RUN dotnet restore ./IncluVisionAPI.csproj

# Agora copia o restante e publica
COPY . .
RUN dotnet publish ./IncluVisionAPI.csproj -c Release -o /app/out /p:UseAppHost=false

# ============================
# STAGE 2 — runtime
# ============================
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app

# Porta interna do container
ENV ASPNETCORE_URLS=http://+:8080
# Por padrão, produção (pode ser sobrescrito por env)
ENV ASPNETCORE_ENVIRONMENT=Production

# Chave JWT via env/compose/secrets
# ENV Jwt__Key=defina_no_compose_ou_secret

EXPOSE 8080

COPY --from=build /app/out ./
ENTRYPOINT ["dotnet", "IncluVisionAPI.dll"]
