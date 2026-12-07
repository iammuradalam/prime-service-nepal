using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // A visitor from abroad
    public class ForeignCustomer : Customer
    {
        public string Country { get; }
        public bool HasInternationalPermit { get; }

        [JsonConstructor]
        public ForeignCustomer(int id, string name, string phone, string country, bool hasInternationalPermit)
            : base(id, name, phone)
        {
            Country = string.IsNullOrWhiteSpace(country) ? "Unknown" : country.Trim();
            HasInternationalPermit = hasInternationalPermit;
        }

        [JsonIgnore]
        public override string CustomerType => $"Foreign ({Country})";

        [JsonIgnore]
        public override string RequiredDocuments => HasInternationalPermit
            ? "Passport + International Driving Permit"
            : "Passport (booking with a driver)";

        // A foreign licence alone is not enough in Nepal
        [JsonIgnore]
        public override bool CanSelfDrive => HasInternationalPermit;
    }
}
