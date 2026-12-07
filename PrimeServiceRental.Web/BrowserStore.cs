using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;
using PrimeServiceNepal.Storage;

namespace PrimeServiceNepal.Web
{
    // Saves the data in the browser's localStorage, as JSON.
    // Third class that implements IDataStore (after JsonFileStore and MemoryStore):
    // RentalCompany works exactly the same, it only gets a different store.
    public class BrowserStore : IDataStore
    {
        private const string StorageKey = "prime-service-rental-data";

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly IJSInProcessRuntime js;

        public BrowserStore(IJSInProcessRuntime js)
        {
            ArgumentNullException.ThrowIfNull(js);
            this.js = js;
        }

        public string Location => "this browser (localStorage)";

        public CompanyData? Load()
        {
            string? json = js.Invoke<string?>("localStorage.getItem", StorageKey);
            if (string.IsNullOrEmpty(json))
            {
                return null; // first visit
            }

            try
            {
                return JsonSerializer.Deserialize<CompanyData>(json, Options);
            }
            catch (Exception ex) when (ex is JsonException || ex is NotSupportedException ||
                                       ex is ArgumentException || ex is InvalidOperationException)
            {
                // Keep a copy of the unreadable data, then start again with the default data
                js.InvokeVoid("localStorage.setItem", StorageKey + ".broken", json);
                Clear();
                throw new InvalidDataException("The saved data could not be read. A backup was kept and the default data was loaded.", ex);
            }
        }

        public void Save(CompanyData data)
        {
            ArgumentNullException.ThrowIfNull(data);
            try
            {
                js.InvokeVoid("localStorage.setItem", StorageKey, JsonSerializer.Serialize(data, Options));
            }
            catch (JSException ex)
            {
                throw new IOException("The browser did not allow saving (storage full or blocked).", ex);
            }
        }

        // Removes everything this app saved, so the next start uses the default data
        public void Clear()
        {
            js.InvokeVoid("localStorage.removeItem", StorageKey);
        }
    }
}
