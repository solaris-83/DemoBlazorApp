// Plain JavaScript that C# calls through IJSRuntime (see Lifecycle.razor).
window.blazorBasics = {
    notify: (message) => alert(message),
    timeZone: () => Intl.DateTimeFormat().resolvedOptions().timeZone
};
