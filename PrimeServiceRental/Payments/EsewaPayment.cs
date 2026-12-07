using System;

namespace PrimeServiceNepal.Payments
{
    // eSewa wallet payment (demo: no real money moves)
    public class EsewaPayment : IPaymentMethod
    {
        private static readonly Random Rng = new Random();

        public string Name => "eSewa";

        public PaymentReceipt Pay(decimal amount, string bookingReference)
        {
            // eSewa-style transaction code
            string transactionId = "ESW" + Rng.Next(10000000, 100000000);
            return new PaymentReceipt(Name, amount, transactionId);
        }
    }
}
