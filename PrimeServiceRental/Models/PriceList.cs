using System;

namespace PrimeServiceNepal.Models
{
    // All prices and rules in one place (sample rates from the Prime Service Nepal demo website).
    // Static class: no objects are created from it, it only holds shared rules.
    public static class PriceList
    {
        public const decimal DriverFeePerDay = 2500m;      // NPR per day
        public const int LongRentalDays = 7;               // from 7 days...
        public const decimal LongRentalDiscount = 0.10m;   // ...10 % off car + driver
        public const decimal AdvancePercent = 0.20m;       // 20 % advance holds the car

        public static decimal RouteMultiplier(RouteType route)
        {
            return route switch
            {
                RouteType.Valley => 1.00m,
                RouteType.OutsideValley => 1.15m,
                RouteType.Mountain => 1.35m,
                _ => throw new ArgumentOutOfRangeException(nameof(route))
            };
        }

        public static decimal PickupFee(PickupOption pickup)
        {
            return pickup switch
            {
                PickupOption.Office => 0m,
                PickupOption.Airport => 2000m,
                PickupOption.Home => 1500m,
                _ => throw new ArgumentOutOfRangeException(nameof(pickup))
            };
        }

        public static string RouteName(RouteType route)
        {
            return route switch
            {
                RouteType.Valley => "Inside Kathmandu Valley",
                RouteType.OutsideValley => "Outside the valley",
                RouteType.Mountain => "Mountain route",
                _ => route.ToString()
            };
        }

        public static string PickupName(PickupOption pickup)
        {
            return pickup switch
            {
                PickupOption.Office => "Office pickup (Budhanilkantha)",
                PickupOption.Airport => "Airport pickup (Tribhuvan Int. Airport)",
                PickupOption.Home => "Home / hotel delivery",
                _ => pickup.ToString()
            };
        }

        // Calculates the full price of a rental
        public static PriceQuote Quote(Vehicle vehicle, DateOnly start, DateOnly end,
                                       PickupOption pickup, RouteType route, bool withDriver)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            int days = Math.Max(1, end.DayNumber - start.DayNumber);

            // Polymorphism: GetDailyPrice and DriverIncluded can be different for each vehicle type
            decimal vehicleCost = vehicle.GetDailyPrice(route) * days;
            decimal driverCost = withDriver && !vehicle.DriverIncluded ? DriverFeePerDay * days : 0m;
            decimal pickupFee = PickupFee(pickup);
            decimal discount = days >= LongRentalDays
                ? Math.Round((vehicleCost + driverCost) * LongRentalDiscount, 0)
                : 0m;

            return new PriceQuote(days, vehicleCost, driverCost, pickupFee, discount);
        }
    }
}
