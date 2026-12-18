# ---------- Stage 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file first so "dotnet restore" is cached
COPY src/DockerDemo.Api/DockerDemo.Api.csproj src/DockerDemo.Api/
RUN dotnet restore src/DockerDemo.Api/DockerDemo.Api.csproj

# Copy the rest of the source and publish
COPY src/ src/
RUN dotnet publish src/DockerDemo.Api/DockerDemo.Api.csproj -c Release -o /app/publish --no-restore

# ---------- Stage 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# .NET 8 images listen on port 8080 by default
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

# Run as the non-root user that ships with the .NET 8 images
USER app

ENTRYPOINT ["dotnet", "DockerDemo.Api.dll"]
