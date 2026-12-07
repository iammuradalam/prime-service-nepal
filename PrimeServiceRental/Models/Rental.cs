using System;
using System.Text.Json.Serialization;

namespace PrimeServiceNepal.Models
{
    // One booking: which customer rents which vehicle, when, and for how much.
    // It stores the IDs of the customer and vehicle (not the objects),
    // so the JSON file stays simple and nothing is saved twice.
    public class Rental
    {
        public string Reference { get; }        // e.g. PSN-261224-4821
        public int CustomerId { get; }
        public string VehicleId { get; }
        public DateOnly StartDate { get; }
        public DateOnly EndDate { get; }        // the day the car comes back
        public PickupOption Pickup { get; }
        public RouteType Route { get; }
        public bool WithDriver { get; }
        public decimal TotalPrice { get; }      // price is fixed when booking

        // These change during the rental, but only through the methods below
        public RentalStatus Status { get; private set; }
        public decimal AdvancePaid { get; private set; }
        public string PaymentInfo { get; private set; }

        [JsonConstructor]
        public Rental(string reference, int customerId, string vehicleId, DateOnly startDate, DateOnly endDate,
                      PickupOption pickup, RouteType route, bool withDriver, decimal totalPrice,
                      RentalStatus status = RentalStatus.Booked, decimal advancePaid = 0m, string paymentInfo = "")
        {
            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException("Reference can't be empty.");
            }
            if (endDate <= startDate)
            {
                throw new ArgumentException("The return date must be after the pickup date.");
            }
            if (totalPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalPrice), "Total price must be greater than zero.");
            }

            Reference = reference;
            CustomerId = customerId;
            VehicleId = vehicleId;
            StartDate = startDate;
            EndDate = endDate;
            Pickup = pickup;
            Route = route;
            WithDriver = withDriver;
            TotalPrice = totalPrice;
            Status = status;
            AdvancePaid = advancePaid;
            PaymentInfo = paymentInfo ?? "";
        }

        [JsonIgnore]
        public int Days => Math.Max(1, EndDate.DayNumber - StartDate.DayNumber);

        [JsonIgnore]
        public decimal StillToPay => TotalPrice - AdvancePaid;

        // Booked or Active rentals block the car for their dates
        [JsonIgnore]
        public bool IsOpen => Status == RentalStatus.Booked || Status == RentalStatus.Active;

        // true if this rental's dates overlap the given dates.
        // A car returned on day X can be picked up again on day X.
        public bool Overlaps(DateOnly start, DateOnly end)
        {
            return StartDate < end && start < EndDate;
        }

        // ----- Status changes (each checks that the change is allowed) -----

        public void Start()
        {
            if (Status != RentalStatus.Booked)
            {
                throw new InvalidOperationException($"Only booked rentals can be started (this one is {Status}).");
            }
            Status = RentalStatus.Active;
        }

        public void Return()
        {
            if (Status != RentalStatus.Active)
            {
                throw new InvalidOperationException($"Only active rentals can be returned (this one is {Status}).");
            }
            Status = RentalStatus.Returned;
        }

        public void Cancel()
        {
            if (Status != RentalStatus.Booked)
            {
                throw new InvalidOperationException($"Only bookings that haven't started can be cancelled (this one is {Status}).");
            }
            Status = RentalStatus.Cancelled;
        }

        public void RecordAdvance(decimal amount, string paymentInfo)
        {
            if (!IsOpen)
            {
                throw new InvalidOperationException("You can't pay for a returned or cancelled rental.");
            }
            if (AdvancePaid > 0)
            {
                throw new InvalidOperationException("The advance has already been paid.");
            }
            if (amount <= 0 || amount > TotalPrice)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Invalid payment amount.");
            }

            AdvancePaid = amount;
            PaymentInfo = paymentInfo ?? "";
        }

        public override string ToString()
        {
            return $"{Reference}  {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}  {Status,-9}  NPR {TotalPrice,9:N0}";
        }
    }
}
