# Fengshui

Feng shui room-fixing game built on an ASP.NET Core Web API. You play a feng shui consultant. Clients send you the rooms that are making their lives harder, and you move, turn, put back and add their furniture until the room follows feng shui rules. The API scores every layout out of 100 and tells you what you fixed.

There are three projects in the solution. `FengShui.Api` is the Web API (.NET 10, EF Core, SQLite), `FengShui.Client` is a Blazor game that only talks to the API over HTTP, and `FengShui.UnitTests` has the NUnit tests. There's also a Postman collection in `Postman/`.

You can play it at https://fengshui-game.politehill-a2d111a6.norwayeast.azurecontainerapps.io and the API docs are at https://fengshui-api.politehill-a2d111a6.norwayeast.azurecontainerapps.io/scalar/v1

![](docs/screenshots/login.png)
![](docs/screenshots/requests.png)
![](docs/screenshots/bedroom.png)

The API has full CRUD for players, clients, rooms, furniture types, rules, requests and layouts. Players sign up with an email and password (hashed with ASP.NET Core's `PasswordHasher`) and every login gives them a fresh API key, which goes in the `X-Api-Key` header. There's an admin role too, for changing the game's data.

Everything is stored in SQLite through EF Core, in 9 tables (one client has many requests, one request has many furniture items, one layout has many placements and so on). Controllers only ever see repository interfaces, and they send back DTOs instead of the stored models, so things like API keys never leak out.

The extras are the Blazor game, the rules engine that scores harmony, the qi flow check (a breadth-first search from the door to the window), and Docker. The Postman collection has 39 tests and there are 29 unit tests.

## Running it

You need the .NET 10 SDK. In two terminals from the solution folder:

```
dotnet run --project FengShui.Api --launch-profile http
dotnet run --project FengShui.Client --launch-profile http
```

The API runs on http://localhost:5252 (docs at `/scalar/v1`) and the game on http://localhost:5045. `dotnet test` runs the unit tests. The database creates and seeds itself the first time the API starts, and the local admin key is in `appsettings.json`.

To run the API in Docker instead:

```
docker build -t fengshui-api .
docker run --rm -p 8080:8080 -e ShowApiDocs=true fengshui-api
```

Then the docs are at http://localhost:8080/scalar/v1. Every new container starts with fresh game data.

## Azure

The same Docker image runs on Azure Container Apps with exactly one replica, because SQLite is a single file inside the container. The live admin key is set as an `Auth__AdminKey` environment variable in Azure, so it's never in the repo. The database resets whenever the container restarts.

The Azure for Students subscription had a few limits I had to work around. It only allows some regions, so the app is in Norway East. It blocks cloud builds, so I build the image locally and push it to Azure Container Registry:

```
az acr login --name cace9c8c6e2facr
docker build -t fengshui-api .
docker tag fengshui-api cace9c8c6e2facr.azurecr.io/fengshui-api:v3
docker push cace9c8c6e2facr.azurecr.io/fengshui-api:v3
az containerapp update --name fengshui-api --resource-group fengshui-rg --image cace9c8c6e2facr.azurecr.io/fengshui-api:v3
```

The app pulls the image with the registry's username and password, because that kind of environment doesn't support managed identity.

The game runs as a second container app from `Dockerfile.client`, also with one replica, since Blazor Server keeps each player's game in the server's memory. It gets the API's address from a `FengShuiApi__BaseUrl` environment variable:

```
docker build -f Dockerfile.client -t fengshui-client .
docker tag fengshui-client cace9c8c6e2facr.azurecr.io/fengshui-client:v1
docker push cace9c8c6e2facr.azurecr.io/fengshui-client:v1
```

## Playing

Sign in or make an account, then pick a client from My Client Requests. Their room opens the way they left it. Drag pieces around, turn them, put them back or bring in more of their furniture, then Check harmony to see your score and which rules are still broken. When you're happy, Finish the consultation to save it and see the before and after report. Finished rooms show as done and open again the way you left them.

## References

- [Service lifetimes (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Multiple service registrations (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/basics#multiple-service-registrations)
- [Authentication overview (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [Securing ASP.NET Core APIs with API keys (C# Corner)](https://www.c-sharpcorner.com/article/securing-asp-net-core-apis-with-api-keys)
- [PasswordHasher (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1)
- [Typed HTTP clients (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests#typed-clients)
- [JsonContent (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.json.jsoncontent)
- [Blazor render modes for the whole app (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes#apply-a-render-mode-to-the-entire-app)
- [Blazor prerendering (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes#prerendering)
- [Protected browser storage (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/protected-browser-storage)
- [Blazor event handling (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/event-handling)
- [Starting tasks at the same time (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/#start-tasks-concurrently)
- [Basic concepts of grid layout (MDN)](https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_grid_layout/Basic_concepts_of_grid_layout)
- [pointer-events (MDN)](https://developer.mozilla.org/en-US/docs/Web/CSS/pointer-events)
- [z-index (MDN)](https://developer.mozilla.org/en-US/docs/Web/CSS/z-index)
- [blazor.web.js 404 after upgrading to .NET 10 (Start Debugging)](https://startdebugging.net/2026/11/fix-blazor-oninitializedasync-not-called-prerender-false-after-upgrading-to-dotnet-10/)
- [Binding with component parameters (Microsoft)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/data-binding#binding-with-component-parameters)
- [Eager loading of related data (Microsoft)](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Data seeding (Microsoft)](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding#model-managed-data)
- [Pre-convention configuration (Microsoft)](https://learn.microsoft.com/en-us/ef/core/modeling/bulk-configuration#pre-convention-configuration)
- [Indexes (Microsoft)](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)
- [ExecuteUpdate and ExecuteDelete (Microsoft)](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Transactions (Microsoft)](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Apply migrations at runtime (Microsoft)](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying#apply-migrations-at-runtime)
- [Designing the infrastructure persistence layer (Microsoft)](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)
- [Generics (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics)
- [Records (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [Tuples (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)
- [params modifier (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/method-parameters#params-modifier)
- [Pattern matching (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns)
- [yield (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Extension methods (Microsoft)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods)
- [User-defined exceptions (Microsoft)](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/how-to-create-user-defined-exceptions)
- [HashSet (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1)
- [Queue (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.queue-1)
- [Enum.GetNames (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.enum.getnames)
- [MailAddress.TryCreate (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.net.mail.mailaddress.trycreate)
- [RandomNumberGenerator (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.randomnumbergenerator)
- [CryptographicOperations.FixedTimeEquals (Microsoft)](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals)
- [Regular expression quick reference (Microsoft)](https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expression-language-quick-reference)
- [Breadth-first search for a graph (GeeksforGeeks)](https://www.geeksforgeeks.org/dsa/breadth-first-search-or-bfs-for-a-graph/)
- [Shortest path in a binary maze (GeeksforGeeks)](https://www.geeksforgeeks.org/dsa/shortest-path-in-a-binary-maze/)
- [Dot product (Maths is Fun)](https://www.mathsisfun.com/algebra/vectors-dot-product.html)
- [Strategy pattern (Refactoring Guru)](https://refactoring.guru/design-patterns/strategy)
- [Unit testing best practices (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices#stub-static-references)
- [Containerize a .NET app (Microsoft)](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)
- [Deploy to Azure Container Apps with az containerapp up (Microsoft)](https://learn.microsoft.com/en-us/azure/container-apps/containerapp-up)
- [Push an image to Azure Container Registry (Microsoft)](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-get-started-docker-cli)
- [Feng shui for the bedroom (Home Beautiful)](https://www.homebeautiful.com.au/bedroom-ideas/feng-shui-for-bedroom/)
- [How to design a bedroom using feng shui (Homes & Gardens)](https://www.homesandgardens.com/interior-design/how-to-design-a-bedroon-using-feng-shui)
- [Feng shui home office ideas (Hunker)](https://www.hunker.com/13728369/feng-shui-home-office-ideas-and-inspiration)
- [Feng shui office layout (OfficeRnD)](https://www.officernd.com/blog/feng-shui-office-layout/)
- [Where to place a sofa for feng shui (Ideal Home)](https://idealhome.co.uk/living-room/where-to-place-a-sofa-for-feng-shui)
- [Feng shui rules for a balanced home (Extra Space)](https://www.extraspace.com/blog/home-organization/home-organization-tips/feng-shui-rules-to-follow-for-a-balanced-home/)
- [Feng shui for your office desk (FlexiSpot)](https://www.flexispot.com/spine-care-center/the-secret-to-enhancing-the-flow-of-energy-in-your-office-desk-with-these-feng-shui-principles)
