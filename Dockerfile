FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

RUN mkdir -p /app/Infrastructure/Data \
    && chown -R $APP_UID /app/Infrastructure/Data

USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/BrazilianLotteryPlatform/BrazilianLotteryPlatform.csproj", "src/BrazilianLotteryPlatform/"]
RUN dotnet restore "src/BrazilianLotteryPlatform/BrazilianLotteryPlatform.csproj"

COPY src/BrazilianLotteryPlatform/ src/BrazilianLotteryPlatform/
WORKDIR /src/src/BrazilianLotteryPlatform
RUN dotnet publish "BrazilianLotteryPlatform.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BrazilianLotteryPlatform.dll"]
