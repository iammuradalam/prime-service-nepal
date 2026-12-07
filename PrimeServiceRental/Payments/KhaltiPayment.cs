using System;

namespace PrimeServiceNepal.Payments
{
    // Khalti wallet payment (demo: no real money moves)
    public class KhaltiPayment : IPaymentMethod
    {
        private static readonly Random Random = new Random();

        public string Name => "Khalti";

        public PaymentReceipt Pay(decimal amount, string bookingReference)
        {
            // Khalti-style transaction code with letters and numbers
            string transactionId = "KHL-" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
            return new PaymentReceipt(Name, amount, transactionId);
        }
    }
}
