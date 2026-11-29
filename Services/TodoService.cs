using BlazorFundamentals.Models;

namespace BlazorFundamentals.Services;

public interface ITodoService
{
    Task<IReadOnlyList<Todo>> GetAllAsync();
    Task<Todo> AddAsync(string title);
    Task ToggleAsync(int id);
    Task DeleteAsync(int id);
}

/// <summary>In-memory implementation. In a real app this would call a database or API.</summary>
public class TodoService : ITodoService
{
    private readonly List<Todo> _items =
    [
        new() { Id = 1, Title = "Read the Overview page", IsDone = true },
        new() { Id = 2, Title = "Break the UI into components" },
        new() { Id = 3, Title = "Try the form validation" }
    ];
    private int _nextId = 4;

    public async Task<IReadOnlyList<Todo>> GetAllAsync()
    {
        await Task.Delay(600); // simulate network latency so the loading state is visible
        return _items.ToList();
    }

    public Task<Todo> AddAsync(string title)
    {
        var todo = new Todo { Id = _nextId++, Title = title.Trim() };
        _items.Add(todo);
        return Task.FromResult(todo);
    }

    public Task ToggleAsync(int id)
    {
        var todo = _items.FirstOrDefault(t => t.Id == id);
        if (todo is not null) todo.IsDone = !todo.IsDone;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _items.RemoveAll(t => t.Id == id);
        return Task.CompletedTask;
    }
}
