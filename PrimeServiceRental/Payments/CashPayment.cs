namespace PrimeServiceNepal.Payments
{
    // Cash paid at the office in Budhanilkantha
    public class CashPayment : IPaymentMethod
    {
        public string Name => "Cash (office)";

        public PaymentReceipt Pay(decimal amount, string bookingReference)
        {
            // A cash receipt uses the booking reference as its number
            return new PaymentReceipt(Name, amount, "CASH-" + bookingReference);
        }
    }
}
