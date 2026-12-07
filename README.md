# Prime Service Nepal

Car rental in Budhanilkantha, Kathmandu: airport pickup at Tribhuvan International Airport, office pickup and home delivery, with or without a driver.

Website and booking system by **Murad Alam**.

| | Address | What it is |
|---|---|---|
| **Customer site** | https://iammuradalam.github.io/prime-service-nepal/ | Public website: fleet, prices, ready-made trips, booking request with licence/ID upload, reviews, Nepali + English |
| **Admin panel** | https://iammuradalam.github.io/prime-service-nepal/admin/ | Staff tool: vehicles, customers, bookings, availability, price calculation and the 20 % advance (eSewa, Khalti or cash) |

The customer site links to the admin panel at the bottom of the page, and the admin panel links back with **Customer site ↗**.

*Demo version: prices and reviews are sample data and payments are simulated. The admin panel keeps its data in the browser it runs in.*

---

## Booking system (C#)

The admin panel is written in **C#**. The same classes run in two ways:

| Version | Folder | How to use |
|---|---|---|
| **Admin panel website** (Blazor WebAssembly: C# running in the browser) | [PrimeServiceRental.Web](PrimeServiceRental.Web/) | Open the admin link above |
| **Console app** (text-based, saves to a JSON file) | [PrimeServiceRental](PrimeServiceRental/) | `cd PrimeServiceRental` then `dotnet run` |

The system is designed with object-oriented programming:
- **Inheritance:** `Vehicle` → `Suv`, `ElectricCar`, `Van`; `Customer` → `NepaliCustomer`, `ForeignCustomer`
- **Interfaces:** `IPaymentMethod`, `IDataStore`
- **Polymorphism and method overriding, collections, and JSON serialization**

📄 **Technical documentation and class diagram:** [PrimeServiceRental/README.md](PrimeServiceRental/README.md)

### Deployment

When C# code changes on the `main` branch, a GitHub Actions workflow ([publish-website.yml](.github/workflows/publish-website.yml)) runs automatically. It:
1. builds the console app,
2. publishes the Blazor admin panel,
3. copies the result to the `admin/` folder, where GitHub Pages serves it.

The `admin/` folder is generated, so edit the code in the two project folders instead. The customer site (`index.html`) is not touched by the workflow.
