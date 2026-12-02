using FengShui.Client.Components;
using FengShui.Client.Services;

var builder = WebApplication.CreateBuilder(args);

//---razor components that run on the server, the browser talks to them over a live connection
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//------who's playing, scoped means one per browser tab in blazor server
builder.Services.AddScoped<PlayerSession>();

//----a typed http client for the api, the address comes from appsettings so the same client works with localhost or azure
//--ref https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests#typed-clients
var apiBase = builder.Configuration["FengShuiApi:BaseUrl"]
    ?? throw new InvalidOperationException("FengShuiApi:BaseUrl is missing from appsettings.json");
builder.Services.AddHttpClient<FengShuiApiClient>(client => client.BaseAddress = new Uri(apiBase));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
