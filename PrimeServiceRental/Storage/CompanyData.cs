using System.Collections.Generic;
using PrimeServiceNepal.Models;

namespace PrimeServiceNepal.Storage
{
    // Everything that is saved in the JSON file.
    // List<Vehicle> and List<Customer> hold subclasses (Suv, Van, ForeignCustomer...);
    // the [JsonDerivedType] attributes on Vehicle and Customer make JSON remember which one.
    public class CompanyData
    {
        public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
