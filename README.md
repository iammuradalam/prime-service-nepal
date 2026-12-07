# Prime Service Nepal

Car rental company in Budhanilkantha, Kathmandu. Concept and code by Murad Alam.

| | Address | What it is |
|---|---|---|
| **Customer site** | https://iammuradalam.github.io/prime-service-nepal/ | The public website for customers: fleet, prices, trips, booking request, reviews, Nepali + English (HTML/JavaScript, `index.html`) |
| **Admin panel** | https://iammuradalam.github.io/prime-service-nepal/admin/ | For staff: manage vehicles, customers and bookings, take the 20 % advance (eSewa, Khalti, cash). Built in **C#** with Blazor WebAssembly |

The customer site links to the admin panel at the bottom of the page, and the admin panel links back with **Customer site ↗**.

*Prices, availability and reviews are samples, and payments are simulated. The two sites don't share data yet: the admin panel saves its data in the browser it runs in.*

---

## C# car rental system (OOP course project, SeAMK)

The admin panel is the Object-Oriented Programming course project. The same C# classes run in two ways:

| Version | Folder | How to use |
|---|---|---|
| **Admin panel website** (Blazor WebAssembly: C# running in the browser) | [PrimeServiceRental.Web](PrimeServiceRental.Web/) | Open the admin link above |
| **Console app** (text-based) | [PrimeServiceRental](PrimeServiceRental/) | `cd PrimeServiceRental` then `dotnet run` |

It covers inheritance (`Vehicle` → `Suv`, `ElectricCar`, `Van`; `Customer` → `NepaliCustomer`, `ForeignCustomer`), interfaces (`IPaymentMethod`, `IDataStore`), polymorphism, method overriding, collections and JSON serialization.

📄 **Documentation, OOP requirements and class diagram:** [PrimeServiceRental/README.md](PrimeServiceRental/README.md)

### How the admin panel is published

When C# code changes on the `main` branch, a GitHub Actions workflow ([publish-website.yml](.github/workflows/publish-website.yml)) runs automatically. It:
1. builds the console app,
2. publishes the Blazor admin panel,
3. copies the result to the `admin/` folder, where GitHub Pages serves it.

The `admin/` folder is generated, so edit the code in the two project folders instead. The customer site (`index.html`) is edited by hand and is not touched by the workflow.
