#---stage 1: build with the full sdk
#----ref https://learn.microsoft.com/en-us/dotnet/core/docker/build-container
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

#------restore on its own first, docker caches this layer so rebuilds after code changes are quicker
COPY FengShui.Api/FengShui.Api.csproj FengShui.Api/
RUN dotnet restore FengShui.Api/FengShui.Api.csproj

COPY FengShui.Api/ FengShui.Api/
RUN dotnet publish FengShui.Api/FengShui.Api.csproj -c Release -o /app/publish --no-restore

#---stage 2: only the runtime, much smaller image, no sdk or source code
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

#--------a folder the non-root user can write to, sqlite needs it for the database file
RUN mkdir /app/data && chown $APP_UID /app/data
USER $APP_UID

ENV ConnectionStrings__FengShui="Data Source=/app/data/FengShui.db"
EXPOSE 8080
ENTRYPOINT ["dotnet", "FengShui.Api.dll"]
