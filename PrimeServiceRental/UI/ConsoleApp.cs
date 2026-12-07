using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PrimeServiceNepal.Models;
using PrimeServiceNepal.Payments;

namespace PrimeServiceNepal.UI
{
    // The text-based user interface: menus, questions and printing.
    // All rules and calculations are in RentalCompany and the model classes.
    public class ConsoleApp
    {
        private readonly RentalCompany company;

        // The payment methods offered to the customer (all used through the interface)
        private readonly List<IPaymentMethod> paymentMethods = new List<IPaymentMethod>
        {
            new EsewaPayment(),
            new KhaltiPayment(),
            new CashPayment()
        };

        public ConsoleApp(RentalCompany company)
        {
            ArgumentNullException.ThrowIfNull(company);
            this.company = company;
        }

        public void Run()
        {
            Console.WriteLine();
            ConsoleInput.Title($"=== {RentalCompany.CompanyName} - Car Rental System ===");
            Console.WriteLine("Airport pickup - office pickup - home delivery. Prices in Nepali rupees (NPR).");
            Console.WriteLine($"Data: {company.DataLocation}");
            if (company.LoadError != null)
            {
                ConsoleInput.Error(company.LoadError);
            }

            while (true)
            {
                Console.WriteLine();
                ConsoleInput.Title("MAIN MENU");
                Console.WriteLine($"1. Vehicles   ({company.Vehicles.Count})");
                Console.WriteLine($"2. Customers  ({company.Customers.Count})");
                Console.WriteLine($"3. Rentals    ({company.Rentals.Count(r => r.IsOpen)} open)");
                Console.WriteLine("4. Price calculator");
                Console.WriteLine("0. Save and exit");

                switch (ConsoleInput.ReadInt("Choose", 0, 4))
                {
                    case 1:
                        VehicleMenu();
                        break;
                    case 2:
                        CustomerMenu();
                        break;
                    case 3:
                        RentalMenu();
                        break;
                    case 4:
                        PriceCalculator();
                        break;
                    case 0:
                        Save();
                        Console.WriteLine("Dhanyabad! Goodbye.");
                        return;
                }
            }
        }

        // =====================================================================
        // VEHICLES
        // =====================================================================

        private void VehicleMenu()
        {
            while (true)
            {
                Console.WriteLine();
                ConsoleInput.Title("VEHICLES");
                Console.WriteLine("1. List all vehicles");
                Console.WriteLine("2. Show available vehicles for dates");
                Console.WriteLine("3. Add a vehicle");
                Console.WriteLine("4. Change a daily rate");
                Console.WriteLine("5. Remove a vehicle");
                Console.WriteLine("0. Back");

                switch (ConsoleInput.ReadInt("Choose", 0, 5))
                {
                    case 1:
                        PrintVehicles(company.Vehicles);
                        break;
                    case 2:
                        ShowAvailableVehicles();
                        break;
                    case 3:
                        AddVehicle();
                        break;
                    case 4:
                        ChangeRate();
                        break;
                    case 5:
                        RemoveVehicle();
                        break;
                    case 0:
                        return;
                }
            }
        }

        private static void PrintVehicles(IReadOnlyList<Vehicle> vehicles)
        {
            Console.WriteLine();
            if (vehicles.Count == 0)
            {
                Console.WriteLine("  No vehicles.");
                return;
            }

            // Polymorphism: each vehicle prints its own category and details
            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine("  " + vehicle);
            }
        }

        private void ShowAvailableVehicles()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly start = ConsoleInput.ReadDate("Pickup date", today);
            DateOnly end = ConsoleInput.ReadDate("Return date", start.AddDays(3));
            if (end <= start)
            {
                ConsoleInput.Error("The return date must be after the pickup date.");
                return;
            }

            List<Vehicle> free = company.GetAvailableVehicles(start, end);
            Console.WriteLine($"Available {start:dd.MM.yyyy} - {end:dd.MM.yyyy}: {free.Count} of {company.Vehicles.Count}");
            PrintVehicles(free);
        }

        private void AddVehicle()
        {
            Console.WriteLine("Vehicle type:");
            Console.WriteLine("  1. SUV");
            Console.WriteLine("  2. Electric car");
            Console.WriteLine("  3. Van (always with driver)");
            Console.WriteLine("  0. Cancel");
            int type = ConsoleInput.ReadInt("Choose", 0, 3);
            if (type == 0)
            {
                return;
            }

            string id = ConsoleInput.ReadText("Short ID, e.g. PRADO2");
            string name = ConsoleInput.ReadText("Name, e.g. Toyota Fortuner");
            int seats = ConsoleInput.ReadInt("Seats", 1, 30, type == 3 ? 14 : 5);
            decimal rate = ConsoleInput.ReadDecimal("Daily rate in NPR", 1, 1000000);

            try
            {
                // Each type asks its own extra questions and creates a different subclass
                Vehicle vehicle = type switch
                {
                    1 => new Suv(id, name, seats, rate,
                                 ConsoleInput.ReadYesNo("Four-wheel drive", true),
                                 ConsoleInput.ReadText("Fuel", "Diesel")),
                    2 => new ElectricCar(id, name, seats, rate,
                                         ConsoleInput.ReadInt("Range on one charge (km)", 50, 1500, 400)),
                    _ => new Van(id, name, seats, rate)
                };

                company.AddVehicle(vehicle);
                Save();
                ConsoleInput.Success($"Added: {vehicle.Name}");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        private void ChangeRate()
        {
            Vehicle? vehicle = ConsoleInput.Choose("Which vehicle?", company.Vehicles,
                v => $"{v.Name} (NPR {v.DailyRate:N0}/day)");
            if (vehicle == null)
            {
                return;
            }

            vehicle.DailyRate = ConsoleInput.ReadDecimal("New daily rate in NPR", 1, 1000000, vehicle.DailyRate);
            Save();
            ConsoleInput.Success($"{vehicle.Name} now costs NPR {vehicle.DailyRate:N0}/day. Existing bookings keep their price.");
        }

        private void RemoveVehicle()
        {
            Vehicle? vehicle = ConsoleInput.Choose("Which vehicle?", company.Vehicles, v => v.Name);
            if (vehicle == null || !ConsoleInput.ReadYesNo($"Remove {vehicle.Name}", false))
            {
                return;
            }

            try
            {
                company.RemoveVehicle(vehicle);
                Save();
                ConsoleInput.Success($"Removed: {vehicle.Name}");
            }
            catch (InvalidOperationException ex)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        // =====================================================================
        // CUSTOMERS
        // =====================================================================

        private void CustomerMenu()
        {
            while (true)
            {
                Console.WriteLine();
                ConsoleInput.Title("CUSTOMERS");
                Console.WriteLine("1. List all customers");
                Console.WriteLine("2. Add a customer");
                Console.WriteLine("3. Show a customer's rentals");
                Console.WriteLine("4. Change a phone number");
                Console.WriteLine("5. Remove a customer");
                Console.WriteLine("0. Back");

                switch (ConsoleInput.ReadInt("Choose", 0, 5))
                {
                    case 1:
                        PrintCustomers();
                        break;
                    case 2:
                        AddCustomer();
                        break;
                    case 3:
                        ShowCustomerRentals();
                        break;
                    case 4:
                        ChangePhone();
                        break;
                    case 5:
                        RemoveCustomer();
                        break;
                    case 0:
                        return;
                }
            }
        }

        private void PrintCustomers()
        {
            Console.WriteLine();
            if (company.Customers.Count == 0)
            {
                Console.WriteLine("  No customers yet.");
                return;
            }

            foreach (Customer customer in company.Customers)
            {
                Console.WriteLine("  " + customer);
                Console.WriteLine($"       Documents: {customer.RequiredDocuments}");
            }
        }

        private void AddCustomer()
        {
            Console.WriteLine("Customer type:");
            Console.WriteLine("  1. Nepali (living in Nepal or abroad)");
            Console.WriteLine("  2. Foreign visitor");
            Console.WriteLine("  0. Cancel");
            int type = ConsoleInput.ReadInt("Choose", 0, 2);
            if (type == 0)
            {
                return;
            }

            string name = ConsoleInput.ReadText("Full name");
            string phone = ConsoleInput.ReadText("Phone / WhatsApp");

            try
            {
                int id = company.NextCustomerId();
                Customer customer = type == 1
                    ? new NepaliCustomer(id, name, phone,
                                         ConsoleInput.ReadYesNo("Has a Nepali driving licence", true),
                                         ConsoleInput.ReadYesNo("Lives abroad (NRN)", false))
                    : new ForeignCustomer(id, name, phone,
                                          ConsoleInput.ReadText("Country"),
                                          ConsoleInput.ReadYesNo("Has an International Driving Permit", false));

                company.AddCustomer(customer);
                Save();
                ConsoleInput.Success($"Added customer #{customer.Id}: {customer.Name}");
                Console.WriteLine($"  Documents needed: {customer.RequiredDocuments}");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        private void ShowCustomerRentals()
        {
            Customer? customer = ChooseCustomer();
            if (customer == null)
            {
                return;
            }

            List<Rental> list = company.GetRentalsFor(customer);
            Console.WriteLine($"{customer.Name}: {list.Count} rental(s)");
            foreach (Rental rental in list)
            {
                PrintRentalLine(rental);
            }
        }

        private void ChangePhone()
        {
            Customer? customer = ChooseCustomer();
            if (customer == null)
            {
                return;
            }

            try
            {
                customer.Phone = ConsoleInput.ReadText("New phone / WhatsApp", customer.Phone);
                Save();
                ConsoleInput.Success("Phone number updated.");
            }
            catch (ArgumentException ex)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        private void RemoveCustomer()
        {
            Customer? customer = ChooseCustomer();
            if (customer == null || !ConsoleInput.ReadYesNo($"Remove {customer.Name}", false))
            {
                return;
            }

            try
            {
                company.RemoveCustomer(customer);
                Save();
                ConsoleInput.Success($"Removed: {customer.Name}");
            }
            catch (InvalidOperationException ex)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        private Customer? ChooseCustomer()
        {
            return ConsoleInput.Choose("Which customer?", company.Customers,
                c => $"#{c.Id} {c.Name} - {c.CustomerType}");
        }

        // =====================================================================
        // RENTALS
        // =====================================================================

        private void RentalMenu()
        {
            while (true)
            {
                Console.WriteLine();
                ConsoleInput.Title("RENTALS");
                Console.WriteLine("1. List all rentals");
                Console.WriteLine("2. New booking");
                Console.WriteLine("3. Show booking details");
                Console.WriteLine("4. Pay 20 % advance (eSewa / Khalti / cash)");
                Console.WriteLine("5. Hand over car (start rental)");
                Console.WriteLine("6. Car returned");
                Console.WriteLine("7. Cancel booking");
                Console.WriteLine("0. Back");

                switch (ConsoleInput.ReadInt("Choose", 0, 7))
                {
                    case 1:
                        ListRentals();
                        break;
                    case 2:
                        NewBooking();
                        break;
                    case 3:
                        ShowRentalDetails();
                        break;
                    case 4:
                        PayAdvance();
                        break;
                    case 5:
                        ChangeStatus("hand over", r => r.Start(), "Car handed over. Have a good trip!");
                        break;
                    case 6:
                        ChangeStatus("return", r => r.Return(), "Car returned. Thank you!");
                        break;
                    case 7:
                        ChangeStatus("cancel", r => r.Cancel(), "Booking cancelled.");
                        break;
                    case 0:
                        return;
                }
            }
        }

        private void ListRentals()
        {
            Console.WriteLine();
            if (company.Rentals.Count == 0)
            {
                Console.WriteLine("  No rentals yet.");
                return;
            }

            foreach (Rental rental in company.Rentals.OrderBy(r => r.StartDate))
            {
                PrintRentalLine(rental);
            }
        }

        private void PrintRentalLine(Rental rental)
        {
            string car = company.FindVehicle(rental.VehicleId)?.Name ?? rental.VehicleId;
            string customer = company.FindCustomer(rental.CustomerId)?.Name ?? $"#{rental.CustomerId}";
            Console.WriteLine($"  {rental}  {car}, {customer}");
        }

        private void NewBooking()
        {
            Customer? customer = ChooseCustomer();
            if (customer == null)
            {
                return;
            }

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly start = ConsoleInput.ReadDate("Pickup date", today.AddDays(1));
            DateOnly end = ConsoleInput.ReadDate("Return date", start.AddDays(3));
            if (end <= start)
            {
                ConsoleInput.Error("The return date must be after the pickup date.");
                return;
            }

            List<Vehicle> free = company.GetAvailableVehicles(start, end);
            Vehicle? vehicle = ConsoleInput.Choose($"Available vehicles {start:dd.MM.} - {end:dd.MM.yyyy}:", free,
                v => $"{v.Name,-26} {v.Category,-9} {v.Seats,2} seats  NPR {v.DailyRate,7:N0}/day");
            if (vehicle == null)
            {
                return;
            }

            PickupOption pickup = ChoosePickup();
            RouteType route = ChooseRoute();

            bool withDriver;
            if (vehicle.DriverIncluded)
            {
                withDriver = true;
                Console.WriteLine($"{vehicle.Name} always comes with a driver (included in the price).");
            }
            else if (!customer.CanSelfDrive)
            {
                withDriver = true;
                Console.WriteLine($"{customer.Name} can't self-drive ({customer.RequiredDocuments}), so a driver is added.");
            }
            else
            {
                withDriver = ConsoleInput.ReadYesNo($"With a driver (+NPR {PriceList.DriverFeePerDay:N0}/day)", false);
            }

            if (!vehicle.CanDriveRoute(route))
            {
                ConsoleInput.Error($"{vehicle.Name} can't be booked for: {PriceList.RouteName(route)}. Choose another car or route.");
                return;
            }

            // Show the price before confirming
            PriceQuote quote = PriceList.Quote(vehicle, start, end, pickup, route, withDriver);
            Console.WriteLine();
            Console.WriteLine($"{vehicle.Name} for {customer.Name}, {PriceList.PickupName(pickup)}, {PriceList.RouteName(route)}:");
            Console.WriteLine(quote);

            if (!ConsoleInput.ReadYesNo("Confirm booking", true))
            {
                Console.WriteLine("Not booked.");
                return;
            }

            try
            {
                Rental rental = company.CreateRental(customer, vehicle, start, end, pickup, route, withDriver);
                Save();
                ConsoleInput.Success($"Booked! Reference: {rental.Reference}");
                Console.WriteLine($"  Documents to bring: {customer.RequiredDocuments}");

                if (ConsoleInput.ReadYesNo($"Pay the 20 % advance now (NPR {quote.Advance:N0})", false))
                {
                    PayAdvanceFor(rental);
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        private void ShowRentalDetails()
        {
            Rental? rental = ChooseRental(company.Rentals.ToList(), "Which booking?");
            if (rental == null)
            {
                return;
            }

            Vehicle? vehicle = company.FindVehicle(rental.VehicleId);
            Customer? customer = company.FindCustomer(rental.CustomerId);

            Console.WriteLine();
            ConsoleInput.Title($"Booking {rental.Reference}");
            Console.WriteLine($"  Customer:   {customer?.Name ?? "(removed)"}  {customer?.Phone}");
            Console.WriteLine($"  Documents:  {customer?.RequiredDocuments}");
            Console.WriteLine($"  Vehicle:    {vehicle?.Name ?? rental.VehicleId}");
            Console.WriteLine($"  Dates:      {rental.StartDate:dd.MM.yyyy} - {rental.EndDate:dd.MM.yyyy} ({rental.Days} days)");
            Console.WriteLine($"  Pickup:     {PriceList.PickupName(rental.Pickup)}");
            Console.WriteLine($"  Route:      {PriceList.RouteName(rental.Route)}");
            Console.WriteLine($"  Driver:     {(rental.WithDriver ? "Yes" : "Self-drive")}");
            Console.WriteLine($"  Status:     {rental.Status}");
            Console.WriteLine($"  Total:      NPR {rental.TotalPrice:N0}");
            Console.WriteLine($"  Paid:       NPR {rental.AdvancePaid:N0}  {rental.PaymentInfo}");
            Console.WriteLine($"  Still due:  NPR {rental.StillToPay:N0}");
        }

        private void PayAdvance()
        {
            List<Rental> unpaid = company.Rentals.Where(r => r.IsOpen && r.AdvancePaid == 0).ToList();
            Rental? rental = ChooseRental(unpaid, "Which booking?");
            if (rental != null)
            {
                PayAdvanceFor(rental);
            }
        }

        private void PayAdvanceFor(Rental rental)
        {
            Console.WriteLine("(Demo payment - no real money is charged.)");
            IPaymentMethod? method = ConsoleInput.Choose("Pay with:", paymentMethods, m => m.Name);
            if (method == null)
            {
                return;
            }

            try
            {
                // Polymorphism: the same call works for eSewa, Khalti and cash
                PaymentReceipt receipt = company.PayAdvance(rental, method);
                Save();
                ConsoleInput.Success($"Paid! {receipt}");
                Console.WriteLine($"  Still due at pickup: NPR {rental.StillToPay:N0}");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        // Start, return and cancel all work the same way, so one method handles them
        private void ChangeStatus(string actionName, Action<Rental> action, string doneMessage)
        {
            Rental? rental = ChooseRental(company.Rentals.Where(r => r.IsOpen).ToList(), $"Which booking to {actionName}?");
            if (rental == null)
            {
                return;
            }

            try
            {
                action(rental);
                Save();
                ConsoleInput.Success(doneMessage);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleInput.Error(ex.Message);
            }
        }

        private Rental? ChooseRental(List<Rental> list, string title)
        {
            return ConsoleInput.Choose(title, list, r =>
            {
                string car = company.FindVehicle(r.VehicleId)?.Name ?? r.VehicleId;
                string customer = company.FindCustomer(r.CustomerId)?.Name ?? $"#{r.CustomerId}";
                return $"{r}  {car}, {customer}";
            });
        }

        // =====================================================================
        // PRICE CALCULATOR (no booking)
        // =====================================================================

        private void PriceCalculator()
        {
            Vehicle? vehicle = ConsoleInput.Choose("Which vehicle?", company.Vehicles,
                v => $"{v.Name} (NPR {v.DailyRate:N0}/day)");
            if (vehicle == null)
            {
                return;
            }

            int days = ConsoleInput.ReadInt("Number of days", 1, 90, 3);
            PickupOption pickup = ChoosePickup();
            RouteType route = ChooseRoute();
            bool withDriver = vehicle.DriverIncluded || ConsoleInput.ReadYesNo("With a driver", false);

            if (!vehicle.CanDriveRoute(route))
            {
                ConsoleInput.Error($"{vehicle.Name} can't be booked for: {PriceList.RouteName(route)}.");
                return;
            }

            DateOnly start = DateOnly.FromDateTime(DateTime.Today);
            PriceQuote quote = PriceList.Quote(vehicle, start, start.AddDays(days), pickup, route, withDriver);

            Console.WriteLine();
            Console.WriteLine($"{vehicle.Name}, {days} day(s), {PriceList.RouteName(route)}, " +
                              $"{(withDriver ? "with driver" : "self-drive")}:");
            Console.WriteLine(quote);
            if (days < PriceList.LongRentalDays)
            {
                Console.WriteLine($"  Tip: from {PriceList.LongRentalDays} days you get 10 % off.");
            }
        }

        // ---------- Small helpers ----------

        private static PickupOption ChoosePickup()
        {
            Console.WriteLine("Pickup:");
            Console.WriteLine($"  1. {PriceList.PickupName(PickupOption.Airport)}  +NPR {PriceList.PickupFee(PickupOption.Airport):N0}");
            Console.WriteLine($"  2. {PriceList.PickupName(PickupOption.Office)}  free");
            Console.WriteLine($"  3. {PriceList.PickupName(PickupOption.Home)}  +NPR {PriceList.PickupFee(PickupOption.Home):N0}");

            return ConsoleInput.ReadInt("Choose", 1, 3, 1) switch
            {
                1 => PickupOption.Airport,
                2 => PickupOption.Office,
                _ => PickupOption.Home
            };
        }

        private static RouteType ChooseRoute()
        {
            Console.WriteLine("Route:");
            Console.WriteLine($"  1. {PriceList.RouteName(RouteType.Valley)}");
            Console.WriteLine($"  2. {PriceList.RouteName(RouteType.OutsideValley)}  (+15 %)");
            Console.WriteLine($"  3. {PriceList.RouteName(RouteType.Mountain)}  (+35 %, not for electric cars)");

            return ConsoleInput.ReadInt("Choose", 1, 3, 1) switch
            {
                1 => RouteType.Valley,
                2 => RouteType.OutsideValley,
                _ => RouteType.Mountain
            };
        }

        private void Save()
        {
            try
            {
                company.Save();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ConsoleInput.Error("Could not save: " + ex.Message);
            }
        }
    }
}
