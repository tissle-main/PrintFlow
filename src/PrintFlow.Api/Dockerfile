# syntax=docker/dockerfile:1
# Build context: repository root.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, using only project and shared build files, so this layer stays cached until dependencies change.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/PrintFlow.Domain/PrintFlow.Domain.csproj src/PrintFlow.Domain/
COPY src/PrintFlow.Application/PrintFlow.Application.csproj src/PrintFlow.Application/
COPY src/PrintFlow.Infrastructure/PrintFlow.Infrastructure.csproj src/PrintFlow.Infrastructure/
COPY src/PrintFlow.Api/PrintFlow.Api.csproj src/PrintFlow.Api/
RUN dotnet restore src/PrintFlow.Api/PrintFlow.Api.csproj

COPY src/PrintFlow.Domain/ src/PrintFlow.Domain/
COPY src/PrintFlow.Application/ src/PrintFlow.Application/
COPY src/PrintFlow.Infrastructure/ src/PrintFlow.Infrastructure/
COPY src/PrintFlow.Api/ src/PrintFlow.Api/
RUN dotnet publish src/PrintFlow.Api/PrintFlow.Api.csproj -c Release -o /app --no-restore -p:UseAppHost=false

# Distroless runtime: no shell or package manager, runs as non-root, includes ICU and tzdata.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "PrintFlow.Api.dll"]