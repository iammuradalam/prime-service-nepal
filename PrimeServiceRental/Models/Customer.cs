using System;
using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // Abstract base class for customers.
    // Nepali and foreign customers need different documents, so each subclass
    // decides who can drive the car themselves (self-drive).
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NepaliCustomer), "nepali")]
    [JsonDerivedType(typeof(ForeignCustomer), "foreign")]
    public abstract class Customer
    {
        private string name = "";
        private string phone = "";

        public int Id { get; }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Customer name can't be empty.");
                }
                name = value.Trim();
            }
        }

        // WhatsApp number, which is how Prime Service Nepal talks to customers
        public string Phone
        {
            get => phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 6)
                {
                    throw new ArgumentException("Enter a valid phone / WhatsApp number.");
                }
                phone = value.Trim();
            }
        }

        protected Customer(int id, string name, string phone)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Customer ID must be positive.");
            }

            Id = id;
            Name = name;
            Phone = phone;
        }

        // ----- Overridden by each subclass (polymorphism) -----

        [JsonIgnore]
        public abstract string CustomerType { get; }

        // Documents the customer must show before getting the car
        [JsonIgnore]
        public abstract string RequiredDocuments { get; }

        // true if the customer may drive without one of our drivers
        [JsonIgnore]
        public abstract bool CanSelfDrive { get; }

        public override string ToString()
        {
            string drive = CanSelfDrive ? "self-drive OK" : "needs a driver";
            return $"#{Id,-3} {Name,-22} {CustomerType,-18} {Phone,-16} {drive}";
        }
    }
}
