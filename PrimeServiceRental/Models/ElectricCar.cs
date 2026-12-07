using System;
using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // An electric vehicle, e.g. BYD Atto 3 or Maxus MIFA 9.
    public class ElectricCar : Vehicle
    {
        // How far the car goes on one charge
        public int RangeKm { get; }

        [JsonConstructor]
        public ElectricCar(string id, string name, int seats, decimal dailyRate, int rangeKm)
            : base(id, name, seats, dailyRate)
        {
            if (rangeKm < 50 || rangeKm > 1500)
            {
                throw new ArgumentOutOfRangeException(nameof(rangeKm), "Range must be between 50 and 1500 km.");
            }
            RangeKm = rangeKm;
        }

        [JsonIgnore]
        public override string Category => "Electric";

        public override string GetDetails()
        {
            return $"Electric, about {RangeKm} km range";
        }

        // Overriding: there are too few charging stations on mountain roads,
        // so electric cars can only be booked in and around the valley
        public override bool CanDriveRoute(RouteType route)
        {
            return route != RouteType.Mountain;
        }
    }
}
