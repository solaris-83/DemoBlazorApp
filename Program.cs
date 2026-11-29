using BlazorFundamentals.Components;
using BlazorFundamentals.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Razor components and enable Blazor Server interactivity.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Register your own services for dependency injection (DI).
//    Scoped = one instance per user circuit (per browser tab).
builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// 3. Map the root component (App.razor) and turn on the interactive server render mode.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(Routes).Assembly);

app.Run();
