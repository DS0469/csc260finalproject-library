namespace LibraryCheckout;

public class Library : ILibraryCatalog
{
    private readonly List<LibraryItem> items = new();

    public void AddItem(LibraryItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (FindItem(item.Id) != null)
            throw new ArgumentException("An item with that ID already exists.", nameof(item));
        items.Add(item);
    }

    public LibraryItem? FindItem(int id)
    {
        foreach (LibraryItem item in items)
        {
            if (item.Id == id)
                return item;
        }
        return null;
    }

    public IReadOnlyList<LibraryItem> GetItems()
    {
        return items.AsReadOnly();
    }
}
