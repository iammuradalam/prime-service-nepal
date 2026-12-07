# Prime Service Nepal — website concept

Demo website for Prime Service Nepal, a car rental company in Budhanilkantha, Kathmandu.

**Live demo:** https://iammuradalam.github.io/prime-service-nepal/

Features: airport pickup at Tribhuvan International Airport, office pickup and home delivery, per-car price calculator and availability, ready-made trips, licence/ID upload, booking confirmation with downloadable PDF, eSewa/Khalti advance payment demo, Google/Facebook/TikTok reviews section, Prime AI chat demo, and Nepali + English.

Concept designed by Murad Alam. Prices, availability and reviews shown are samples.

---

## C# car rental system (OOP course project)

The folder **[PrimeServiceRental](PrimeServiceRental/)** contains a console-based Car Rental System in C# (.NET 8), made for the Object-Oriented Programming course at SeAMK. It uses the same fleet, sample prices and booking rules as this website: airport, office or home pickup, driver fee, route surcharge, 10 % long-rental discount, 20 % advance via eSewa, Khalti or cash, and `PSN-` booking references.

It covers inheritance (`Vehicle` → `Suv`, `ElectricCar`, `Van`; `Customer` → `NepaliCustomer`, `ForeignCustomer`), interfaces (`IPaymentMethod`, `IDataStore`), polymorphism, method overriding, collections and JSON serialization.

Run it with:

```
cd PrimeServiceRental
dotnet run
```

Read more in the **[project README](PrimeServiceRental/README.md)** and see the **[class diagram](PrimeServiceRental/docs/ClassDiagram.png)**.
