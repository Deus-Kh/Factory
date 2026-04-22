namespace Factory;

public abstract class DBProvider
{
    private IDatabase? _instance;

    protected abstract IDatabase CreateNewDB();

    public IDatabase CreateDatabase()
    {
        _instance ??= CreateNewDB();
        return _instance;
    }
}
