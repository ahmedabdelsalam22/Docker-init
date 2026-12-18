# Docker Demo – .NET 8 Web API

A tiny case study that shows how to containerize an ASP.NET Core Web API with Docker.
The project is intentionally simple so the focus stays on Docker.

## What's inside

```text
docker-dotnet-demo/
├── src/DockerDemo.Api/
│   ├── DockerDemo.Api.csproj   # .NET 8 web project
│   ├── Program.cs              # Minimal API (in-memory products)
│   ├── appsettings.json
│   └── requests.http           # Ready-made requests for VS / VS Code
├── Dockerfile                  # Multi-stage build (SDK → ASP.NET runtime)
├── .dockerignore
├── docker-compose.yml
├── DOCKER_COMMANDS.md          # Every Docker command for this demo, explained
└── README.md
```

## API endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/` | Hello message + container name |
| GET | `/health` | Health check |
| GET | `/api/products` | List products |
| GET | `/api/products/{id}` | One product |
| POST | `/api/products` | Add a product `{ "name": "...", "price": 0 }` |

## Case study: how the Dockerfile works

1. **Build stage** uses `mcr.microsoft.com/dotnet/sdk:8.0`, which has the full SDK.
   The `.csproj` is copied first and restored on its own, so Docker caches the NuGet restore
   layer and later builds only redo it when dependencies change.
2. **Runtime stage** uses the much smaller `mcr.microsoft.com/dotnet/aspnet:8.0` image and copies
   only the published output. The SDK never ships in the final image.
3. The container listens on port **8080** and runs as the built-in non-root `app` user.

## Quick start

```bash
docker build -t docker-dotnet-demo:1.0 .
docker run -d -p 8080:8080 --name dotnet-demo-api docker-dotnet-demo:1.0
curl http://localhost:8080/api/products
```

Or with Compose:

```bash
docker compose up -d --build
```

Then open <http://localhost:8080/api/products>.

Stop and clean up:

```bash
docker rm -f dotnet-demo-api      # or: docker compose down
```

See **[DOCKER_COMMANDS.md](DOCKER_COMMANDS.md)** for the full list of commands with explanations.

## Run without Docker (optional)

```bash
cd src/DockerDemo.Api
dotnet run --urls http://localhost:8080
```
