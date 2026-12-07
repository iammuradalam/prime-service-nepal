using System;
using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // A sport utility vehicle, e.g. Toyota Land Cruiser Prado or Mahindra Scorpio.
    // Inheritance: an Suv IS a Vehicle and adds its own properties.
    public class Suv : Vehicle
    {
        public bool FourWheelDrive { get; }
        public string Fuel { get; }

        [JsonConstructor]
        public Suv(string id, string name, int seats, decimal dailyRate, bool fourWheelDrive, string fuel)
            : base(id, name, seats, dailyRate) // calls the Vehicle constructor
        {
            FourWheelDrive = fourWheelDrive;
            Fuel = string.IsNullOrWhiteSpace(fuel) ? "Diesel" : fuel.Trim();
        }

        [JsonIgnore]
        public override string Category => "SUV";

        public override string GetDetails()
        {
            return $"{(FourWheelDrive ? "4x4" : "2WD")}, {Fuel}";
        }
    }
}
