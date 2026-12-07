namespace PrimeServiceNepal.Storage
{
    // Interface: anything that can load and save the company's data.
    // Implemented by JsonFileStore (real file) and MemoryStore (demo mode, nothing saved).
    public interface IDataStore
    {
        string Location { get; }

        // Returns null when nothing has been saved yet
        CompanyData? Load();

        void Save(CompanyData data);
    }
}
