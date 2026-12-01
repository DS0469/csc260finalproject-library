namespace LibraryCheckout;

public abstract class LibraryItem
{
    public int Id { get; }
    public string Title { get; }

    protected LibraryItem(int id, string title)
    {
        if (id <= 0)
            throw new ArgumentException("The ID must be a positive number.", nameof(id));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("The title cannot be blank.", nameof(title));

        Id = id;
        Title = title.Trim();
    }

    public abstract string GetDescription();
}
