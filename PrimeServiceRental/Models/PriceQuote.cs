using System;
using System.Text;

namespace PrimeServiceNepal.Models
{
    // The result of a price calculation. All values are in Nepali rupees (NPR).
    // Immutable: once created, the numbers can't be changed.
    public class PriceQuote
    {
        public int Days { get; }
        public decimal VehicleCost { get; }
        public decimal DriverCost { get; }
        public decimal PickupFee { get; }
        public decimal Discount { get; }
        public decimal Total { get; }
        public decimal Advance { get; }

        public PriceQuote(int days, decimal vehicleCost, decimal driverCost, decimal pickupFee, decimal discount)
        {
            Days = days;
            VehicleCost = vehicleCost;
            DriverCost = driverCost;
            PickupFee = pickupFee;
            Discount = discount;
            Total = vehicleCost + driverCost + pickupFee - discount;
            Advance = Math.Round(Total * PriceList.AdvancePercent, 0);
        }

        public override string ToString()
        {
            var text = new StringBuilder();
            text.AppendLine($"  Car ({Days} day{(Days == 1 ? "" : "s")}):     NPR {VehicleCost,10:N0}");
            text.AppendLine($"  Driver:              NPR {DriverCost,10:N0}");
            text.AppendLine($"  Pickup / delivery:   NPR {PickupFee,10:N0}");
            if (Discount > 0)
            {
                text.AppendLine($"  Long rental -10 %:  -NPR {Discount,10:N0}");
            }
            text.AppendLine($"  TOTAL:               NPR {Total,10:N0}");
            text.Append($"  Advance (20 %):      NPR {Advance,10:N0}");
            return text.ToString();
        }
    }
}
