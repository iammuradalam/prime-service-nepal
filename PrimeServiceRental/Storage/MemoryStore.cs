namespace PrimeServiceNepal.Storage
{
    // Keeps the data only in memory - nothing is written to disk.
    // Used for demo mode:  dotnet run -- --demo
    public class MemoryStore : IDataStore
    {
        private CompanyData? saved;

        public string Location => "memory only (demo mode, nothing is saved)";

        public CompanyData? Load()
        {
            return saved;
        }

        public void Save(CompanyData data)
        {
            saved = data;
        }
    }
}
