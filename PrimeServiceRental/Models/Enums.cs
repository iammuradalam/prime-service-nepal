namespace PrimeServiceNepal.Models
{
    // Where the trip goes. Longer and harder routes cost more (see PriceList).
    public enum RouteType
    {
        Valley,         // inside Kathmandu Valley
        OutsideValley,  // e.g. Pokhara, Chitwan
        Mountain        // mountain roads
    }

    // How the customer gets the car
    public enum PickupOption
    {
        Office,   // office in Budhanilkantha
        Airport,  // Tribhuvan International Airport
        Home      // delivered to home or hotel
    }

    // The life of a rental: Booked -> Active -> Returned (or Booked -> Cancelled)
    public enum RentalStatus
    {
        Booked,
        Active,
        Returned,
        Cancelled
    }
}
