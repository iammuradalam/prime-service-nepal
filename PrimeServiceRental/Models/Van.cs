using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // A large van for groups, families and weddings, e.g. Toyota Hiace.
    // Vans are always rented with one of our drivers.
    public class Van : Vehicle
    {
        [JsonConstructor]
        public Van(string id, string name, int seats, decimal dailyRate)
            : base(id, name, seats, dailyRate)
        {
        }

        [JsonIgnore]
        public override string Category => "Van";

        public override string GetDetails()
        {
            return "Driver included, room for luggage";
        }

        // Overriding: the driver is part of the van's daily rate,
        // so no extra driver fee is added (see PriceList.Quote)
        [JsonIgnore]
        public override bool DriverIncluded => true;
    }
}
