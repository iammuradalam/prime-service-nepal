using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PrimeServiceNepal.Payments;
using PrimeServiceNepal.Storage;

namespace PrimeServiceNepal.Models
{
    // The business: keeps the vehicles, customers and rentals in collections (List<T>)
    // and contains all the rules for booking. The user interface only calls these methods.
    public class RentalCompany
    {
        public const string CompanyName = "Prime Service Nepal";

        private readonly IDataStore store;   // interface: JsonFileStore or MemoryStore
        private readonly List<Vehicle> vehicles = new List<Vehicle>();
        private readonly List<Customer> customers = new List<Customer>();
        private readonly List<Rental> rentals = new List<Rental>();
        private readonly Random random = new Random();

        // Read-only views: other classes can look at the lists but not change them directly
        public IReadOnlyList<Vehicle> Vehicles => vehicles;
        public IReadOnlyList<Customer> Customers => customers;
        public IReadOnlyList<Rental> Rentals => rentals;

        public string DataLocation => store.Location;
        public string? LoadError { get; }

        public RentalCompany(IDataStore store)
        {
            ArgumentNullException.ThrowIfNull(store);
            this.store = store;

            CompanyData? data = null;
            try
            {
                data = store.Load();
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
            {
                LoadError = ex.Message;
            }

            if (data == null)
            {
                AddStartingData(); // first run: the fleet from the website
            }
            else
            {
                vehicles.AddRange(data.Vehicles ?? new List<Vehicle>());
                customers.AddRange(data.Customers ?? new List<Customer>());
                rentals.AddRange(data.Rentals ?? new List<Rental>());
            }
        }

        // ---------- Vehicles ----------

        public Vehicle? FindVehicle(string id)
        {
            return vehicles.FirstOrDefault(v => v.Id.Equals((id ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public void AddVehicle(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);
            if (FindVehicle(vehicle.Id) != null)
            {
                throw new InvalidOperationException($"A vehicle with ID {vehicle.Id} already exists.");
            }
            vehicles.Add(vehicle);
        }

        public void RemoveVehicle(Vehicle vehicle)
        {
            if (rentals.Any(r => r.VehicleId == vehicle.Id && r.IsOpen))
            {
                throw new InvalidOperationException($"{vehicle.Name} has open bookings and can't be removed.");
            }
            vehicles.Remove(vehicle);
        }

        public bool IsAvailable(Vehicle vehicle, DateOnly start, DateOnly end)
        {
            return !rentals.Any(r => r.VehicleId == vehicle.Id && r.IsOpen && r.Overlaps(start, end));
        }

        public List<Vehicle> GetAvailableVehicles(DateOnly start, DateOnly end)
        {
            return vehicles.Where(v => IsAvailable(v, start, end)).ToList();
        }

        // ---------- Customers ----------

        public int NextCustomerId()
        {
            return customers.Count == 0 ? 1 : customers.Max(c => c.Id) + 1;
        }

        public Customer? FindCustomer(int id)
        {
            return customers.FirstOrDefault(c => c.Id == id);
        }

        public void AddCustomer(Customer customer)
        {
            ArgumentNullException.ThrowIfNull(customer);
            if (FindCustomer(customer.Id) != null)
            {
                throw new InvalidOperationException($"A customer with ID {customer.Id} already exists.");
            }
            customers.Add(customer);
        }

        public void RemoveCustomer(Customer customer)
        {
            if (rentals.Any(r => r.CustomerId == customer.Id && r.IsOpen))
            {
                throw new InvalidOperationException($"{customer.Name} has open bookings and can't be removed.");
            }
            customers.Remove(customer);
        }

        public List<Rental> GetRentalsFor(Customer customer)
        {
            return rentals.Where(r => r.CustomerId == customer.Id).ToList();
        }

        // ---------- Rentals ----------

        public Rental CreateRental(Customer customer, Vehicle vehicle, DateOnly start, DateOnly end,
                                   PickupOption pickup, RouteType route, bool withDriver)
        {
            ArgumentNullException.ThrowIfNull(customer);
            ArgumentNullException.ThrowIfNull(vehicle);

            if (start < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException("The pickup date can't be in the past.");
            }
            if (end <= start)
            {
                throw new ArgumentException("The return date must be after the pickup date.");
            }

            // Polymorphism: each vehicle type decides which routes it can drive
            if (!vehicle.CanDriveRoute(route))
            {
                throw new InvalidOperationException($"{vehicle.Name} can't be booked for: {PriceList.RouteName(route)}.");
            }

            // Vans always come with a driver
            bool driver = withDriver || vehicle.DriverIncluded;

            // Polymorphism: each customer type decides who may self-drive
            if (!driver && !customer.CanSelfDrive)
            {
                throw new InvalidOperationException(
                    $"{customer.Name} can't self-drive (needs: {customer.RequiredDocuments}). Book with a driver instead.");
            }

            if (!IsAvailable(vehicle, start, end))
            {
                throw new InvalidOperationException($"{vehicle.Name} is already booked for some of these dates.");
            }

            PriceQuote quote = PriceList.Quote(vehicle, start, end, pickup, route, driver);
            var rental = new Rental(NewReference(start), customer.Id, vehicle.Id, start, end,
                                    pickup, route, driver, quote.Total);
            rentals.Add(rental);
            return rental;
        }

        public Rental? FindRental(string reference)
        {
            return rentals.FirstOrDefault(r => r.Reference.Equals((reference ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Pays the 20 % advance with any payment method.
        // Polymorphism through an interface: eSewa, Khalti and cash all work the same way here.
        public PaymentReceipt PayAdvance(Rental rental, IPaymentMethod method)
        {
            ArgumentNullException.ThrowIfNull(rental);
            ArgumentNullException.ThrowIfNull(method);

            decimal amount = Math.Round(rental.TotalPrice * PriceList.AdvancePercent, 0);
            PaymentReceipt receipt = method.Pay(amount, rental.Reference);
            rental.RecordAdvance(receipt.Amount, receipt.ToString());
            return receipt;
        }

        // Booking reference like the website: PSN-<pickup date yyMMdd>-<4 random digits>
        private string NewReference(DateOnly start)
        {
            string reference;
            do
            {
                reference = $"PSN-{start:yyMMdd}-{random.Next(1000, 10000)}";
            }
            while (FindRental(reference) != null);

            return reference;
        }

        // ---------- Saving ----------

        public void Save()
        {
            var data = new CompanyData
            {
                Vehicles = vehicles.ToList(),
                Customers = customers.ToList(),
                Rentals = rentals.ToList()
            };
            store.Save(data);
        }

        // The fleet and sample rates from the Prime Service Nepal demo website,
        // plus two example customers so the program can be tried at once
        private void AddStartingData()
        {
            vehicles.Add(new Suv("PRADO", "Toyota Land Cruiser Prado", 7, 16000m, true, "Diesel"));
            vehicles.Add(new Suv("LC250", "Toyota Land Cruiser 250", 7, 30000m, true, "Diesel"));
            vehicles.Add(new Suv("SCORPIO", "Mahindra Scorpio", 7, 8000m, true, "Diesel"));
            vehicles.Add(new ElectricCar("ATTO3", "BYD Atto 3", 5, 7500m, 400));
            vehicles.Add(new ElectricCar("MIFA9", "Maxus MIFA 9", 7, 15000m, 440));
            vehicles.Add(new Van("HIACE", "Toyota Hiace", 14, 11000m));

            customers.Add(new ForeignCustomer(1, "Anna Virtanen", "+358 40 123 4567", "Finland", true));
            customers.Add(new NepaliCustomer(2, "Sita Sharma", "+977 980 000 0000", false, true));
        }
    }
}
