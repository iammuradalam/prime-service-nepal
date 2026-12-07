using System;
using System.IO;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Storage
{
    // Saves and loads the data as a JSON file (serialization / deserialization)
    public class JsonFileStore : IDataStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,                                   // easy to read
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  // keeps special characters readable
            Converters = { new JsonStringEnumConverter() }          // "Airport" instead of 1
        };

        private readonly string filePath;

        public string Location => filePath;

        public JsonFileStore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path can't be empty.");
            }
            this.filePath = filePath;
        }

        public CompanyData? Load()
        {
            if (!File.Exists(filePath))
            {
                return null; // first run
            }

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<CompanyData>(json, Options);
            }
            catch (Exception ex) when (ex is JsonException || ex is NotSupportedException ||
                                       ex is ArgumentException || ex is InvalidOperationException ||
                                       ex is TargetInvocationException)
            {
                // Keep a copy of the broken file so nothing is lost, then start fresh
                File.Copy(filePath, filePath + ".broken", true);
                throw new InvalidDataException(
                    $"The data file could not be read, so the program started with the default data. " +
                    $"A copy of the old file was kept as {Path.GetFileName(filePath)}.broken.", ex);
            }
        }

        public void Save(CompanyData data)
        {
            ArgumentNullException.ThrowIfNull(data);
            string json = JsonSerializer.Serialize(data, Options);

            // Write a temporary file first, then replace the real one,
            // so a crash while saving can't leave a half-written file
            string tempPath = filePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, filePath, true);
        }
    }
}
