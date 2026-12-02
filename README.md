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

## References
- [Service lifetimes (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Eager Loading of Related Data (Microsoft)](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Containerize a .NET app (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)
- [Apply migrations at runtime (Microsoft)](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying#apply-migrations-at-runtime)
