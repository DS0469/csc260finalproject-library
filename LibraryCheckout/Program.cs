namespace LibraryCheckout;

internal static class Program
{
    private static void Main()
    {
        ILibraryCatalog catalog = new Library();
        ConsoleMenu menu = new ConsoleMenu(catalog);
        menu.Run();
    }
}
