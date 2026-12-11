namespace DotnetApi.Api;

public record Item(int Id, string Name);
public record CreateItemRequest(string Name);

public interface IItemStore
{
    IReadOnlyList<Item> GetAll();
    Item Add(string name);
}

public class InMemoryItemStore : IItemStore
{
    private readonly List<Item> _items = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<Item> GetAll()
    {
        lock (_lock) return _items.ToList();
    }

    public Item Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        lock (_lock)
        {
            var item = new Item(_nextId++, name.Trim());
            _items.Add(item);
            return item;
        }
    }
}
