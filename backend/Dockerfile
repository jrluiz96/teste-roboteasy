FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/RoboteasyChat.Domain/RoboteasyChat.Domain.csproj src/RoboteasyChat.Domain/
COPY src/RoboteasyChat.Application/RoboteasyChat.Application.csproj src/RoboteasyChat.Application/
COPY src/RoboteasyChat.Infrastructure/RoboteasyChat.Infrastructure.csproj src/RoboteasyChat.Infrastructure/
COPY src/RoboteasyChat.Api/RoboteasyChat.Api.csproj src/RoboteasyChat.Api/

# Restore the Api project directly (it pulls in Domain/Application/Infrastructure via
# ProjectReference) instead of the whole .slnx, so the image build doesn't need to
# resolve the test projects (Testcontainers, Refit, etc) at all.
RUN dotnet restore src/RoboteasyChat.Api/RoboteasyChat.Api.csproj

COPY src/ src/

RUN dotnet publish src/RoboteasyChat.Api/RoboteasyChat.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl is used by the docker-compose healthcheck to probe /health.
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Docker
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "RoboteasyChat.Api.dll"]
