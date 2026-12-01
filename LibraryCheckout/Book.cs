namespace LibraryCheckout;

public class Book : LibraryItem
{
    public string Author { get; }

    public Book(int id, string title, string author) : base(id, title)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("The author cannot be blank.", nameof(author));
        Author = author.Trim();
    }

    public override string GetDescription()
    {
        return $"[{Id}] Book: {Title} | Author: {Author}";
    }
}
