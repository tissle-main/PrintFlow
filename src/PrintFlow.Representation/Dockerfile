# syntax=docker/dockerfile:1
# Build context: repository root.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/PrintFlow.Representation/PrintFlow.Representation.csproj src/PrintFlow.Representation/
RUN dotnet restore src/PrintFlow.Representation/PrintFlow.Representation.csproj

# Download the Tailwind standalone CLI in its own cached layer; the build target then finds it and skips the download.
RUN dotnet msbuild src/PrintFlow.Representation/PrintFlow.Representation.csproj -t:TailwindInstall -nologo -v:q

COPY src/PrintFlow.Representation/ src/PrintFlow.Representation/
RUN dotnet publish src/PrintFlow.Representation/PrintFlow.Representation.csproj -c Release -o /app --no-restore

# Static files served by nginx as a non-root user on port 8080.
FROM nginxinc/nginx-unprivileged:stable-alpine AS runtime
COPY docker/nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/wwwroot /usr/share/nginx/html
ENV API_UPSTREAM=api:8080
EXPOSE 8080