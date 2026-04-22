using Factory;

DBProvider provider = new SQLProvider();
IDatabase db = provider.CreateDatabase();
db.Connect();
db.Disconnect();

provider = new MongoDBProvider();
db = provider.CreateDatabase();
db.Connect();
db.Disconnect();
