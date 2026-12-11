# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DotnetApi.sln ./
COPY src/DotnetApi.Api/DotnetApi.Api.csproj src/DotnetApi.Api/
COPY tests/DotnetApi.UnitTests/DotnetApi.UnitTests.csproj tests/DotnetApi.UnitTests/
COPY tests/DotnetApi.IntegrationTests/DotnetApi.IntegrationTests.csproj tests/DotnetApi.IntegrationTests/
RUN dotnet restore
COPY . .

FROM build AS test
RUN dotnet test -c Release --no-restore \
    --logger "trx;LogFileName=results.trx" --results-directory /testresults

FROM build AS publish
RUN dotnet publish src/DotnetApi.Api/DotnetApi.Api.csproj -c Release --no-restore \
    -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "DotnetApi.Api.dll"]
