# Blazor Fundamentals

A small Blazor Web App (Interactive Server) with one page per core concept.

## Run it

Requires the .NET 8 SDK or newer (https://dotnet.microsoft.com/download).
If you have a newer SDK only, edit `TargetFramework` in `BlazorFundamentals.csproj`
(for example `net10.0`).

```bash
cd BlazorFundamentals
dotnet run
# or, with live reload:
dotnet watch
```

Open the URL printed in the terminal (http://localhost:5100 by default).

## What each page teaches

| Page | File | Concepts |
|------|------|----------|
| Overview | `Pages/Home.razor` | Routable component, `@foreach`, records in `@code` |
| Events and state | `Pages/Counter.razor` | `@onclick`, event args, lambdas, component state |
| Data binding | `Pages/Binding.razor` | `@bind`, `@bind:event`, `@bind:after`, `@if`, `@switch`, `@key` |
| Component parameters | `Pages/Parameters.razor` + `Shared/*` | `[Parameter]`, `EventCallback`, `RenderFragment`, `@bind-Value`, generics, cascading values, scoped CSS |
| Lifecycle | `Pages/Lifecycle.razor` | `OnInitialized(Async)`, `OnParametersSet`, `OnAfterRender`, `IDisposable`, `ElementReference`, JS interop |
| Services (DI) | `Pages/Todos.razor` + `Services/` | `@inject`, interfaces, async loading, service lifetimes |
| Forms | `Pages/Forms.razor` + `Models/RegistrationModel.cs` | `EditForm`, input components, DataAnnotations, validation messages |
| Routing | `Pages/Routing.razor` | Multiple `@page` routes, route constraints, query strings, `NavigationManager` |

## Things to try

1. Add a new page: create `Components/Pages/About.razor` with `@page "/about"`, then add a `NavLink`.
2. Make `ITodoService` call a real API with `HttpClient`.
3. Change the render mode in `App.razor` to see how prerendering duplicates `OnInitialized`.
4. Add a validation rule to `RegistrationModel` and watch the form react.

## Blazor Server vs WebAssembly

This project runs C# on the server and syncs the UI over a SignalR connection.
The component code you see here is the same in WebAssembly: only the hosting
setup in `Program.cs` and `App.razor` differs.
