//----one place that registers every rule check, so Program.cs stays short
using FengShui.Api.RulesEngine.Checks;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// adds the rules engine to dependency injection
/// </summary>
public static class RulesEngineRegistration
{
    /// <summary>
    /// registers every rule check and the layout checker
    /// </summary>
    /// <param name="services">the app's services</param>
    /// <returns>the same services, so calls can be chained</returns>
    //------ref https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/basics#multiple-service-registrations
    public static IServiceCollection AddRulesEngine(this IServiceCollection services)
    {
        //---the checks don't remember anything between calls, so one shared copy of each is enough
        services.AddSingleton<IRuleCheck, CoffinCheck>();
        services.AddSingleton<IRuleCheck, BedSeesDoorCheck>();
        services.AddSingleton<IRuleCheck, BedSolidWallCheck>();
        services.AddSingleton<IRuleCheck, BedUnderWindowCheck>();
        services.AddSingleton<IRuleCheck, MirrorFacesBedCheck>();
        services.AddSingleton<IRuleCheck, DeskSeesDoorCheck>();
        services.AddSingleton<IRuleCheck, DeskKnowledgeCheck>();
        services.AddSingleton<IRuleCheck, SofaSolidWallCheck>();
        services.AddSingleton<IRuleCheck, SofaSeesDoorCheck>();
        services.AddSingleton<IRuleCheck, DoorClearCheck>();
        services.AddSingleton<IRuleCheck, QiReachesWindowCheck>();
        services.AddSingleton<IRuleCheck, NoStuckCornersCheck>();
        services.AddSingleton<IRuleCheck, PlantWealthCheck>();

        //--------scoped like the repositories, because it uses the rule repository
        services.AddScoped<ILayoutChecker, LayoutChecker>();
        return services;
    }
}