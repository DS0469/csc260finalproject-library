namespace LibraryCheckout;

public class DVD : LibraryItem
{
    public int RuntimeMinutes { get; }

    public DVD(int id, string title, int runtimeMinutes) : base(id, title)
    {
        if (runtimeMinutes <= 0)
            throw new ArgumentException("The runtime must be a positive number.", nameof(runtimeMinutes));
        RuntimeMinutes = runtimeMinutes;
    }

    public override string GetDescription()
    {
        return $"[{Id}] DVD: {Title} | Runtime: {RuntimeMinutes} minutes";
    }
}
