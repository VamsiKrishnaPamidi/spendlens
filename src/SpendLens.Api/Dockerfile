# Build context = repository root:
#   docker build -f src/SpendLens.Api/Dockerfile -t spendlens-api:dev .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, so this layer is cached until a .csproj changes
COPY src/SpendLens.Api/SpendLens.Api.csproj src/SpendLens.Api/
COPY src/SpendLens.ServiceDefaults/SpendLens.ServiceDefaults.csproj src/SpendLens.ServiceDefaults/
RUN dotnet restore src/SpendLens.Api/SpendLens.Api.csproj

COPY src/SpendLens.Api src/SpendLens.Api
COPY src/SpendLens.ServiceDefaults src/SpendLens.ServiceDefaults
RUN dotnet publish src/SpendLens.Api/SpendLens.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "SpendLens.Api.dll"]
