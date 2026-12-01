namespace LibraryCheckout;

public interface ILibraryCatalog
{
    void AddItem(LibraryItem item);
    LibraryItem? FindItem(int id);
    IReadOnlyList<LibraryItem> GetItems();
}
