namespace Factory;

public sealed class SqlDB : IDatabase
{
    public void Connect()
    {
        Console.WriteLine("Connected to SQL Database");
    }

    public void Disconnect()
    {
        Console.WriteLine("Disconnected from SQL Database");
    }
}
