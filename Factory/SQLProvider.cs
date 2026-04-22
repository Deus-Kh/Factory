namespace Factory;

public sealed class SQLProvider : DBProvider
{
    protected override IDatabase CreateNewDB()
    {
        return new SqlDB();
    }
}
