# Prime Service Nepal – Car Rental System (C#)

**Live website:** https://iammuradalam.github.io/prime-service-nepal/

A car rental system for Prime Service Nepal, a car rental company in Budhanilkantha, Kathmandu. Made by Murad Alam for the Object-Oriented Programming course at SeAMK.

The same C# classes run in two ways:

| Version | Folder | How to use |
|---|---|---|
| **Website** (Blazor WebAssembly: C# running in the browser) | [PrimeServiceRental.Web](PrimeServiceRental.Web/) | Open the live link above |
| **Console app** (text-based) | [PrimeServiceRental](PrimeServiceRental/) | `cd PrimeServiceRental` then `dotnet run` |

Both use the fleet, sample prices and booking rules of Prime Service Nepal:
- airport, office or home pickup
- driver fee and route surcharge
- 10 % off for long rentals
- 20 % advance via eSewa, Khalti or cash
- `PSN-` booking references

📄 **Documentation, OOP requirements and class diagram:** [PrimeServiceRental/README.md](PrimeServiceRental/README.md)

## How the website is published

When C# code changes on the `main` branch, a GitHub Actions workflow ([publish-website.yml](.github/workflows/publish-website.yml)) runs automatically. It:
1. builds the console app,
2. publishes the Blazor website,
3. copies the result (`index.html`, `css/`, `_framework/`) to the root of this repository, where GitHub Pages serves it.

So `index.html` and `_framework/` in the root are generated files. Edit the code in the two project folders instead.

*Prices are sample rates and payments are simulated. The earlier HTML demo website is kept in the git history (commit `e342881`).*
