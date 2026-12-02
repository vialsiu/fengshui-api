# Feng Shui Interior Design API

This is a feng shui room-fixing game. You work as an interior design consultant, solving issues for clients and getting paid for your generous help. 
Move, rotate, add and remove furniture until the room follows the rules of feng shui to satisfy the client.

## How to run
- .NET 10 SDK
- `dotnet run --project FengShui.Api`
- `dotnet test`

## Run with Docker
- `docker build -t fengshui-api .`
- `docker run --rm -p 8080:8080 -e ShowApiDocs=true fengshui-api`
- API docs at http://localhost:8080/scalar/v1
- The database is created and seeded when the container starts, so every new container starts from the original game data

## Live on Azure
- API docs: https://fengshui-api.politehill-a2d111a6.norwayeast.azurecontainerapps.io/scalar/v1
- Runs the same Docker image as above on Azure Container Apps, with exactly 1 replica because SQLite is a single file inside the container
- The admin key is set as the `Auth__AdminKey` environment variable in Azure, so the live key is never in the repo
- Deploy notes, because the Azure for Students subscription has some limits:
  - it only allows certain regions, so the app runs in Norway East
  - it blocks cloud builds (ACR Tasks), so the image is built locally and pushed to Azure Container Registry:
    - `az acr login --name cace9c8c6e2facr`
    - `docker build -t fengshui-api .`
    - `docker tag fengshui-api cace9c8c6e2facr.azurecr.io/fengshui-api:v1`
    - `docker push cace9c8c6e2facr.azurecr.io/fengshui-api:v1`
  - the app pulls the image with the registry's username and password, because the environment doesn't support managed identity
- The database is rebuilt from the seed data whenever the container restarts

## References
- [Service lifetimes (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Eager Loading of Related Data (Microsoft)](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Containerize a .NET app (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)
- [Apply migrations at runtime (Microsoft)](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying#apply-migrations-at-runtime)
- [Deploy to Azure Container Apps with az containerapp up (Microsoft)](https://learn.microsoft.com/en-us/azure/container-apps/containerapp-up)
- [Push an image to Azure Container Registry (Microsoft)](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-get-started-docker-cli)
