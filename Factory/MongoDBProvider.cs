namespace Factory;

public sealed class MongoDBProvider : DBProvider
{
    protected override IDatabase CreateNewDB()
    {
        return new MongoDB();
    }
}
