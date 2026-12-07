using System;
using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // Abstract base class for every vehicle in the fleet.
    // Abstraction: you can't create a plain "Vehicle", only an Suv, ElectricCar or Van.
    // The attributes below let JSON save and load the right subclass (polymorphic serialization).
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(Suv), "suv")]
    [JsonDerivedType(typeof(ElectricCar), "electric")]
    [JsonDerivedType(typeof(Van), "van")]
    public abstract class Vehicle
    {
        private string name = "";
        private int seats;
        private decimal dailyRate;

        // Short code such as "PRADO". It never changes, so it has no setter.
        public string Id { get; }

        // Encapsulation: properties check their values before storing them
        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Vehicle name can't be empty.");
                }
                name = value.Trim();
            }
        }

        public int Seats
        {
            get => seats;
            set
            {
                if (value < 1 || value > 30)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Seats must be between 1 and 30.");
                }
                seats = value;
            }
        }

        // Base price per day in Nepali rupees (NPR), inside Kathmandu Valley
        public decimal DailyRate
        {
            get => dailyRate;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Daily rate must be greater than zero.");
                }
                dailyRate = value;
            }
        }

        // Constructor: protected, because only subclasses may call it
        protected Vehicle(string id, string name, int seats, decimal dailyRate)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Vehicle ID can't be empty.");
            }

            Id = id.Trim().ToUpperInvariant();
            Name = name;
            Seats = seats;
            DailyRate = dailyRate;
        }

        // ----- Members that subclasses must or can override (polymorphism) -----

        // "SUV", "Electric" or "Van"
        [JsonIgnore]
        public abstract string Category { get; }

        // Extra information that is different for each kind of vehicle
        public abstract string GetDetails();

        // Some vehicles always come with a driver (Van overrides this)
        [JsonIgnore]
        public virtual bool DriverIncluded => false;

        // Some vehicles can't be used on every route (ElectricCar overrides this)
        public virtual bool CanDriveRoute(RouteType route) => true;

        // Price per day for a route: the base rate times the route multiplier
        public virtual decimal GetDailyPrice(RouteType route)
        {
            return DailyRate * PriceList.RouteMultiplier(route);
        }

        // Method overriding: replaces object.ToString() so a vehicle prints nicely
        public override string ToString()
        {
            return $"{Id,-8} {Name,-26} {Category,-9} {Seats,2} seats   NPR {DailyRate,7:N0}/day   {GetDetails()}";
        }
    }
}
