# Docker Commands – .NET API Demo

Every command you need to build, run, inspect and clean up this demo, in the order you would use them.

> **Note:** The outputs shown below are *simulated examples* of what Docker prints.
> IDs, sizes and times will differ on your machine.
> Nothing here changes your computer's network settings: the only thing exposed is port `8080` for the demo container.

---

## 0. Check Docker is installed

```bash
docker --version
docker compose version
docker info
```

Example output:

```text
Docker version 27.3.1, build ce12230
Docker Compose version v2.29.7
```

---

## 1. Get the project

```bash
git clone https://github.com/ahmedabdelsalam22/docker-dotnet-demo.git
cd docker-dotnet-demo
```

---

## 2. Build the image

```bash
docker build -t docker-dotnet-demo:1.0 .
```

| Part | Meaning |
|------|---------|
| `build` | Build an image from a Dockerfile |
| `-t docker-dotnet-demo:1.0` | Name (tag) the image `docker-dotnet-demo`, version `1.0` |
| `.` | Build context = current folder |

Example output:

```text
[+] Building 42.3s (14/14) FINISHED
 => [build 1/6] FROM mcr.microsoft.com/dotnet/sdk:8.0
 => [build 4/6] RUN dotnet restore src/DockerDemo.Api/DockerDemo.Api.csproj
 => [build 6/6] RUN dotnet publish ... -o /app/publish
 => [final 3/3] COPY --from=build /app/publish .
 => naming to docker.io/library/docker-dotnet-demo:1.0
```

List images:

```bash
docker images
docker image ls docker-dotnet-demo
```

```text
REPOSITORY           TAG   IMAGE ID       CREATED          SIZE
docker-dotnet-demo   1.0   3f2a9c1d7b44   10 seconds ago   220MB
```

See the layers of the image:

```bash
docker history docker-dotnet-demo:1.0
```

---

## 3. Run a container

```bash
docker run -d -p 8080:8080 --name dotnet-demo-api docker-dotnet-demo:1.0
```

| Flag | Meaning |
|------|---------|
| `-d` | Run in the background (detached) |
| `-p 8080:8080` | Map host port 8080 → container port 8080 |
| `--name dotnet-demo-api` | Give the container a friendly name |

Run with an environment variable:

```bash
docker run -d -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development --name dotnet-demo-api docker-dotnet-demo:1.0
```

Run on a different host port (if 8080 is busy):

```bash
docker run -d -p 5000:8080 --name dotnet-demo-api docker-dotnet-demo:1.0
```

Run in the foreground and remove the container when you stop it (`Ctrl+C`):

```bash
docker run --rm -p 8080:8080 docker-dotnet-demo:1.0
```

---

## 4. Test the API

```bash
curl http://localhost:8080/
curl http://localhost:8080/health
curl http://localhost:8080/api/products
curl http://localhost:8080/api/products/1
curl -X POST http://localhost:8080/api/products -H "Content-Type: application/json" -d "{\"name\":\"Monitor\",\"price\":300}"
```

Example output of `curl http://localhost:8080/`:

```json
{
  "message": "Hello from .NET inside Docker!",
  "environment": "Production",
  "machine": "a1b2c3d4e5f6",
  "time": "2026-12-18T18:50:00Z"
}
```

`machine` is the container ID, which proves the response came from inside the container.

On Windows PowerShell you can use:

```powershell
Invoke-RestMethod http://localhost:8080/api/products
```

---

## 5. Inspect running containers

```bash
docker ps                      # running containers
docker ps -a                   # all containers, including stopped
docker logs dotnet-demo-api    # container logs
docker logs -f dotnet-demo-api # follow logs live (Ctrl+C to exit)
docker stats dotnet-demo-api   # live CPU / memory usage
docker inspect dotnet-demo-api # full JSON details
docker port dotnet-demo-api    # port mappings
docker top dotnet-demo-api     # processes in the container
```

Example output of `docker ps`:

```text
CONTAINER ID   IMAGE                    COMMAND                  STATUS         PORTS                    NAMES
a1b2c3d4e5f6   docker-dotnet-demo:1.0   "dotnet DockerDemo.A…"   Up 2 minutes   0.0.0.0:8080->8080/tcp   dotnet-demo-api
```

Example output of `docker logs dotnet-demo-api`:

```text
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

---

## 6. Get inside the container

```bash
docker exec -it dotnet-demo-api bash
```

Inside the container:

```bash
ls /app
whoami        # prints: app (non-root user)
exit
```

---

## 7. Stop, start, restart, remove

```bash
docker stop dotnet-demo-api
docker start dotnet-demo-api
docker restart dotnet-demo-api
docker rm dotnet-demo-api        # remove a stopped container
docker rm -f dotnet-demo-api     # stop and remove in one step
```

---

## 8. Docker Compose (the easy way)

Build and start everything defined in `docker-compose.yml`:

```bash
docker compose up -d --build
```

Other compose commands:

```bash
docker compose ps            # list compose services
docker compose logs -f api   # follow logs of the api service
docker compose restart api   # restart the service
docker compose stop          # stop without removing
docker compose down          # stop and remove containers and the compose network
docker compose down --rmi local  # also remove the image compose built
```

> `docker compose up` creates a small private network just for this demo's containers
> (`docker-dotnet-demo_default`), managed only by Docker. `docker compose down` removes it.
> It does not touch your PC's network adapters or settings.

---

## 9. Tag and push to Docker Hub (optional)

```bash
docker login
docker tag docker-dotnet-demo:1.0 <your-dockerhub-username>/docker-dotnet-demo:1.0
docker push <your-dockerhub-username>/docker-dotnet-demo:1.0
```

Pull it on another machine and run:

```bash
docker pull <your-dockerhub-username>/docker-dotnet-demo:1.0
docker run -d -p 8080:8080 <your-dockerhub-username>/docker-dotnet-demo:1.0
```

---

## 10. Save / load an image as a file (no registry needed)

```bash
docker save -o docker-dotnet-demo.tar docker-dotnet-demo:1.0
docker load -i docker-dotnet-demo.tar
```

---

## 11. Clean up

```bash
docker rm -f dotnet-demo-api          # remove the container
docker rmi docker-dotnet-demo:1.0     # remove the image
docker image prune                    # remove dangling images
docker system df                      # show disk used by Docker
```

> `docker system prune -a` removes **all** unused images, containers and build cache on your machine,
> not just this demo's. Use it only if you are sure.

---

## Quick reference

| Task | Command |
|------|---------|
| Build image | `docker build -t docker-dotnet-demo:1.0 .` |
| Run container | `docker run -d -p 8080:8080 --name dotnet-demo-api docker-dotnet-demo:1.0` |
| List containers | `docker ps -a` |
| View logs | `docker logs -f dotnet-demo-api` |
| Shell inside | `docker exec -it dotnet-demo-api bash` |
| Stop & remove | `docker rm -f dotnet-demo-api` |
| Compose up | `docker compose up -d --build` |
| Compose down | `docker compose down` |
