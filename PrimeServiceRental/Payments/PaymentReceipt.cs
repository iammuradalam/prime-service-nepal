using System;

namespace PrimeServiceNepal.Payments
{
    // Proof of a payment
    public class PaymentReceipt
    {
        public string Method { get; }
        public decimal Amount { get; }
        public string TransactionId { get; }
        public DateTime Time { get; }

        public PaymentReceipt(string method, decimal amount, string transactionId)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
            }

            Method = method;
            Amount = amount;
            TransactionId = transactionId;
            Time = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Method} {TransactionId}, NPR {Amount:N0}, {Time:dd.MM.yyyy HH:mm}";
        }
    }
}
