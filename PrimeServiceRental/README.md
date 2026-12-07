# Prime Service Nepal – Car Rental System

A console-based car rental system written in C# for the Object-Oriented Programming course at SeAMK.

**Author:** Murad Alam  
**Language / platform:** C# 12, .NET 8 (runs on macOS, Windows and Linux)

The project is based on my own earlier work: a demo website I designed for **Prime Service Nepal**, a car rental company in Budhanilkantha, Kathmandu, that serves visitors from abroad and Nepalis coming home. The fleet, the sample prices and the booking rules (airport pickup, driver fee, route surcharge, long-rental discount, 20 % advance with eSewa or Khalti, `PSN-` booking references) come from that website. Here they are rebuilt as an object-oriented C# program.

---

## How to run

You need the .NET SDK (8 or newer). In a terminal, go to the project folder and run:

```
dotnet run
```

The data is saved in **`rental_data.json`** in the same folder. On the first start, the program creates the fleet from the website and two sample customers.

**Demo mode** (command-line argument; nothing is saved to disk):

```
dotnet run -- --demo
```

### Website version

The same classes also run as a website, the admin panel: **https://iammuradalam.github.io/prime-service-nepal/admin/**

The web version is in the folder [`../PrimeServiceRental.Web`](../PrimeServiceRental.Web/). It's a Blazor WebAssembly app, which means C# running in the browser. It doesn't copy the code: its project file links the `Models`, `Payments` and `Storage` folders of this project. Only the user interface is different:

| | Console app | Website |
|---|---|---|
| User interface | `UI/ConsoleApp.cs` | `Pages/*.razor` |
| Data storage | `JsonFileStore` → `rental_data.json` | `BrowserStore` → the browser's localStorage |

To run the website on your own computer:

```
cd ../PrimeServiceRental.Web
dotnet run
```

Then open the address it prints, for example `http://localhost:5000`.

In every menu you type a number and press Enter. When a value is shown in `[brackets]`, pressing Enter uses that value. Dates are typed as `24.12.2026`.

---

## What the program does

| Menu | Functions |
|---|---|
| **Vehicles** | list the fleet · show available vehicles for chosen dates · add an SUV, electric car or van · change a daily rate · remove a vehicle (not if it has open bookings) |
| **Customers** | list customers and the documents they need · add a Nepali or foreign customer · show a customer's rentals · change a phone number · remove a customer |
| **Rentals** | list all rentals · new booking with price breakdown · booking details · pay the 20 % advance (eSewa, Khalti or cash) · hand over the car · car returned · cancel a booking |
| **Price calculator** | price for any car, number of days, pickup option, route and driver choice, without booking |

### Business rules

| Rule | Value (sample rates in NPR) |
|---|---|
| Vehicle price | daily rate × route multiplier × days |
| Route multiplier | inside Kathmandu Valley ×1.00 · outside the valley ×1.15 · mountain route ×1.35 |
| Driver | NPR 2,500 per day (included in the price for vans) |
| Pickup / delivery | office free · airport NPR 2,000 · home or hotel NPR 1,500 |
| Long rental | 7 days or more: 10 % off car and driver |
| Advance | 20 % of the total holds the car |
| Electric cars | can't be booked for mountain routes (too few charging stations) |
| Self-drive | Nepali customers need a Nepali driving licence; foreign customers need an International Driving Permit. Otherwise the booking must include a driver. |
| Availability | a car can't be booked twice for overlapping dates; a car returned on a day can be picked up again the same day |

**Example:** Toyota Land Cruiser Prado, 3 days, inside the valley, self-drive, airport pickup:  
16,000 × 3 = 48,000 + airport 2,000 = **NPR 50,000**; advance 20 % = NPR 10,000.

---

## Course requirements and where they are met

| Requirement | Where in the code |
|---|---|
| **Classes and objects** | 20 classes, 2 interfaces and 3 enums in four folders; objects are created for every vehicle, customer, rental, payment and receipt |
| **Constructors** | every class has one; `Vehicle` and `Customer` have *protected* constructors called by subclasses with `: base(...)` |
| **Properties** | validated properties, e.g. `Vehicle.DailyRate` must be > 0 and `Customer.Phone` can't be empty; read-only properties for values that never change (`Id`, `Reference`) |
| **Encapsulation** | private fields; lists are exposed only as `IReadOnlyList<T>`; `Rental.Status` changes only through `Start()`, `Return()` and `Cancel()`, which check that the change is allowed |
| **Inheritance (at least 2 subclasses)** | `Vehicle` → `Suv`, `ElectricCar`, `Van` · `Customer` → `NepaliCustomer`, `ForeignCustomer` |
| **Abstract classes** | `Vehicle` and `Customer` are abstract, with abstract members `Category`, `GetDetails()`, `CustomerType`, `RequiredDocuments`, `CanSelfDrive` |
| **Interfaces (at least 2 implementing classes)** | `IPaymentMethod` → `EsewaPayment`, `KhaltiPayment`, `CashPayment` · `IDataStore` → `JsonFileStore`, `MemoryStore`, and `BrowserStore` in the web version |
| **Polymorphism** | `PriceList.Quote()` calls `vehicle.GetDailyPrice()` and `vehicle.DriverIncluded` without knowing the vehicle type · `RentalCompany.CreateRental()` asks `vehicle.CanDriveRoute()` and `customer.CanSelfDrive` · `RentalCompany.PayAdvance()` works with any `IPaymentMethod` · the program works with any `IDataStore` |
| **Method overriding** | `ElectricCar.CanDriveRoute()` (no mountain routes) · `Van.DriverIncluded` (always true) · `Category` and `GetDetails()` in every vehicle · `ToString()` in `Vehicle`, `Customer`, `Rental`, `PriceQuote`, `PaymentReceipt` |
| **Collections** | `List<Vehicle>`, `List<Customer>`, `List<Rental>` in `RentalCompany`; LINQ for searching and filtering (`Where`, `Any`, `FirstOrDefault`, `OrderBy`) |
| **JSON serialization to a file** | `JsonFileStore` saves and loads with `System.Text.Json`. `[JsonPolymorphic]` and `[JsonDerivedType]` on `Vehicle` and `Customer` store which subclass each object is (`"type": "suv"`), so the right subclass is created again when loading. Enums are saved as text. |
| **Text-based user interface** | `ConsoleApp` (menus) and `ConsoleInput` (input checking). A web interface with the same classes is in `PrimeServiceRental.Web` |
| **Error handling** | invalid input is asked again; rule violations throw exceptions that the menus catch and show in red; a broken data file is kept as `rental_data.json.broken` and the program starts with default data |
| **Command-line arguments** | `--demo` chooses `MemoryStore` instead of `JsonFileStore` |
| **Class diagram** | `docs/ClassDiagram.png` (also `.svg`; source `.dot` for Graphviz) |

---

## Project structure

```
PrimeServiceRental/
├── Program.cs                  start: reads the arguments, creates the store, company and UI
├── Models/
│   ├── Vehicle.cs              abstract base class
│   ├── Suv.cs                  : Vehicle
│   ├── ElectricCar.cs          : Vehicle (no mountain routes)
│   ├── Van.cs                  : Vehicle (driver always included)
│   ├── Customer.cs             abstract base class
│   ├── NepaliCustomer.cs       : Customer
│   ├── ForeignCustomer.cs      : Customer
│   ├── Rental.cs               one booking and its status
│   ├── Enums.cs                RouteType, PickupOption, RentalStatus
│   ├── PriceList.cs            all prices and the price calculation
│   ├── PriceQuote.cs           result of a price calculation
│   └── RentalCompany.cs        collections and all booking rules
├── Payments/
│   ├── IPaymentMethod.cs       interface
│   ├── EsewaPayment.cs         : IPaymentMethod
│   ├── KhaltiPayment.cs        : IPaymentMethod
│   ├── CashPayment.cs          : IPaymentMethod
│   └── PaymentReceipt.cs
├── Storage/
│   ├── IDataStore.cs           interface
│   ├── JsonFileStore.cs        : IDataStore (JSON file)
│   ├── MemoryStore.cs          : IDataStore (demo mode)
│   └── CompanyData.cs          what is saved
├── UI/
│   ├── ConsoleApp.cs           menus
│   └── ConsoleInput.cs         reading and checking input
└── docs/
    └── ClassDiagram.png
```

The user interface (`UI`) only shows menus and reads input. The rules live in `RentalCompany` and the model classes. Because of this split, the website version (`PrimeServiceRental.Web`) uses exactly the same classes, and only the user interface and the storage class are different.

## Class diagram

![Class diagram](docs/ClassDiagram.png)

Notation: a solid line with a hollow triangle means inheritance, and a dashed line with a hollow triangle means an interface implementation. A diamond means "has" (1 → \*), and a dashed arrow means "uses". Abstract classes and members are in *italics*.

## Example of the saved JSON (shortened)

```json
{
  "Vehicles": [
    {
      "type": "suv",
      "FourWheelDrive": true,
      "Fuel": "Diesel",
      "Id": "PRADO",
      "Name": "Toyota Land Cruiser Prado",
      "Seats": 7,
      "DailyRate": 16000
    }
  ],
  "Rentals": [
    {
      "Reference": "PSN-261224-4821",
      "CustomerId": 1,
      "VehicleId": "PRADO",
      "StartDate": "2026-12-24",
      "EndDate": "2026-12-27",
      "Pickup": "Airport",
      "Route": "Valley",
      "WithDriver": false,
      "TotalPrice": 50000,
      "Status": "Booked",
      "AdvancePaid": 10000,
      "PaymentInfo": "eSewa ESW48213377, NPR 10,000, 07.12.2026 19:30"
    }
  ]
}
```

*Prices are sample rates from the demo website, and payments are simulated (no real money is charged).*
