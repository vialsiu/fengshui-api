using FengShui.Api.Auth;
using FengShui.Api.Data;
using FengShui.Api.Repositories;
using FengShui.Api.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using FengShui.Api.Services;
using FengShui.Api.RulesEngine;

namespace FengShui.Api;

/// <summary>
/// starts the fengshui api
/// </summary>
public class Program
{
    /// <summary>
    /// sets up the services and the request pipeline, then runs the api
    /// </summary>
    /// <param name="args">command line arguments</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //---controllers instead of minimal apis, one controller per resource
        builder.Services.AddControllers();
        //-----makes the openapi document so the endpoints can be tried out
        builder.Services.AddOpenApi();

        //------sqlite database, same setup as the movie api lab, falls back to a local file
        var connectionString = builder.Configuration.GetConnectionString("FengShui") ?? "Data Source=FengShui.db";
        builder.Services.AddSqlite<FengShuiContext>(connectionString);

        //---one repository per table, controllers ask for the interface and get the ef version
        //------scoped = a new one for every request, the same lifetime as the context they use
        //----ref https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes
        builder.Services.AddScoped<IFurnitureTypeRepository, EfFurnitureTypeRepository>();
        builder.Services.AddScoped<IRuleRepository, EfRuleRepository>();
        builder.Services.AddScoped<IRoomRepository, EfRoomRepository>();
        builder.Services.AddScoped<IClientRepository, EfClientRepository>();
        builder.Services.AddScoped<IRequestRepository, EfRequestRepository>();
        builder.Services.AddScoped<ILayoutRepository, EfLayoutRepository>();
        builder.Services.AddScoped<IPlayerRepository, EfPlayerRepository>();
        //------the placement service is shared by saving, checking and qi flow
        builder.Services.AddScoped<IPlacementService, PlacementService>();
        //-----every rule check plus the checker that runs them
        builder.Services.AddRulesEngine();
        //---the consultation report uses the rules engine, so it's registered after it
        builder.Services.AddScoped<IConsultationReporter, ConsultationReporter>();
        //------asp.net core's own password hasher, it salts and hashes so passwords are never stored as they were typed
        builder.Services.AddSingleton<IPasswordHasher<Player>, PasswordHasher<Player>>();
        //--------api key login, the handler reads the X-Api-Key header on every request
        builder.Services.AddAuthentication(ApiKeyDefaults.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyDefaults.SchemeName, null);
        builder.Services.AddAuthorization();

        var app = builder.Build();

        //-------a fresh clone or a new container has no database file, so make it and add the seed data
        //---does nothing if the database is already up to date
        //----ref https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying#apply-migrations-at-runtime
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FengShuiContext>();
            db.Database.Migrate();
        }

        //----the api docs show while developing, or anywhere ShowApiDocs is switched on (docker, azure)
        if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("ShowApiDocs"))
        {
            app.MapOpenApi();
            //------scalar page at /scalar/v1, set up the same way as the comments api lab
            app.MapScalarApiReference(options =>
            {
                options.Title = "fengshui API";
                options.Theme = ScalarTheme.BluePlanet;
                options.Layout = ScalarLayout.Modern;
                options.HideClientButton = true;
            });
        }

        app.UseHttpsRedirection();

        //---who is it first, then what are they allowed to do
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}