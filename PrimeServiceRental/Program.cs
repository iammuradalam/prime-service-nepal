using System;
using System.IO;
using System.Linq;
using PrimeServiceNepal.Models;
using PrimeServiceNepal.Storage;
using PrimeServiceNepal.UI;

// Prime Service Nepal - Car Rental System
//
//   dotnet run             -> data is saved to rental_data.json
//   dotnet run -- --demo   -> demo mode, nothing is saved (command line argument)

Console.OutputEncoding = System.Text.Encoding.UTF8;

bool demoMode = args.Contains("--demo");

// Both classes implement IDataStore, so RentalCompany works with either one
IDataStore store = demoMode
    ? new MemoryStore()
    : new JsonFileStore(Path.Combine(Environment.CurrentDirectory, "rental_data.json"));

var company = new RentalCompany(store);
var app = new ConsoleApp(company);
app.Run();
