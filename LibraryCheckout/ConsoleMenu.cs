namespace LibraryCheckout;

public class ConsoleMenu
{
    private readonly ILibraryCatalog catalog;

    public ConsoleMenu(ILibraryCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        this.catalog = catalog;
    }

    public void Run()
    {
        Console.WriteLine("LIBRARY CHECKOUT SYSTEM - MIDPOINT VERSION");
        Console.WriteLine("Catalog features are ready. Loan features are still planned.");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Add a book or DVD");
            Console.WriteLine("2. View catalog");
            Console.WriteLine("3. Find item by ID");
            Console.WriteLine("4. Check out item (not implemented yet)");
            Console.WriteLine("5. Return item (not implemented yet)");
            Console.WriteLine("6. Calculate late fee (not implemented yet)");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();
            if (choice == null || choice.Trim() == "0")
                break;

            try
            {
                switch (choice.Trim())
                {
                    case "1": AddItem(); break;
                    case "2": ViewCatalog(); break;
                    case "3": FindItem(); break;
                    case "4":
                    case "5":
                    case "6":
                        Console.WriteLine("This feature is planned for the second half of the project.");
                        break;
                    default:
                        Console.WriteLine("Please choose a menu option from 0 to 6.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                break;
            }
            catch (ArgumentException error)
            {
                Console.WriteLine($"Could not add item: {error.Message.Split('\n')[0]}");
            }
        }
        Console.WriteLine("Goodbye. The in-memory catalog is not saved after exit.");
    }

    private void AddItem()
    {
        string type = ReadText("Item type (B = Book, D = DVD): ").ToUpperInvariant();
        if (type != "B" && type != "D")
        {
            Console.WriteLine("Please enter B or D. Item was not added.");
            return;
        }

        int id = ReadPositiveInt("Unique ID: ");
        if (catalog.FindItem(id) != null)
        {
            Console.WriteLine("An item with that ID already exists. Item was not added.");
            return;
        }

        string title = ReadText("Title: ");
        LibraryItem item;
        if (type == "B")
            item = new Book(id, title, ReadText("Author: "));
        else
            item = new DVD(id, title, ReadPositiveInt("Runtime in minutes: "));

        catalog.AddItem(item);
        Console.WriteLine($"Added: {item.GetDescription()}");
    }

    private void ViewCatalog()
    {
        IReadOnlyList<LibraryItem> items = catalog.GetItems();
        if (items.Count == 0)
        {
            Console.WriteLine("The catalog is empty. Add a book or DVD first.");
            return;
        }
        Console.WriteLine($"CATALOG ({items.Count} items)");
        foreach (LibraryItem item in items)
            Console.WriteLine(item.GetDescription());
    }

    private void FindItem()
    {
        int id = ReadPositiveInt("Item ID to find: ");
        LibraryItem? item = catalog.FindItem(id);
        Console.WriteLine(item == null ? "No item was found with that ID." : item.GetDescription());
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("Please enter a value; it cannot be blank.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            string input = ReadText(prompt);
            if (int.TryParse(input, out int number) && number > 0)
                return number;
            Console.WriteLine("Please enter a positive whole number.");
        }
    }
}
