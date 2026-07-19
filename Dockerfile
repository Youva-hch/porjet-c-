FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS build
WORKDIR /src

COPY Locatic.sln ./
COPY src/Locatic.Domain/Locatic.Domain.csproj src/Locatic.Domain/
COPY src/Locatic.Application/Locatic.Application.csproj src/Locatic.Application/
COPY src/Locatic.Infrastructure/Locatic.Infrastructure.csproj src/Locatic.Infrastructure/
COPY src/Locatic.Web/Locatic.Web.csproj src/Locatic.Web/
RUN dotnet restore src/Locatic.Web/Locatic.Web.csproj

COPY src/ src/
RUN dotnet publish src/Locatic.Web/Locatic.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__Locatic="Data Source=/data/locatic.db"
EXPOSE 8080

RUN mkdir -p /data && chown "$APP_UID:$APP_UID" /data
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Locatic.Web.dll"]
