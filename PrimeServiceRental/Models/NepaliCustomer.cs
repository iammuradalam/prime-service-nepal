using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // A Nepali customer - living in Nepal or a Non-Resident Nepali (NRN) visiting home
    public class NepaliCustomer : Customer
    {
        public bool HasDrivingLicence { get; }
        public bool LivesAbroad { get; }

        [JsonConstructor]
        public NepaliCustomer(int id, string name, string phone, bool hasDrivingLicence, bool livesAbroad)
            : base(id, name, phone)
        {
            HasDrivingLicence = hasDrivingLicence;
            LivesAbroad = livesAbroad;
        }

        [JsonIgnore]
        public override string CustomerType => LivesAbroad ? "Nepali (NRN)" : "Nepali";

        [JsonIgnore]
        public override string RequiredDocuments => HasDrivingLicence
            ? "Nepali driving licence"
            : "Citizenship card (booking with a driver)";

        [JsonIgnore]
        public override bool CanSelfDrive => HasDrivingLicence;
    }
}
