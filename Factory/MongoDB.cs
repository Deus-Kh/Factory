namespace Factory;

public sealed class MongoDB : IDatabase
{
    public void Connect()
    {
        Console.WriteLine("Connected to MongoDB");
    }

    public void Disconnect()
    {
        Console.WriteLine("Disconnected from MongoDB");
    }
}
