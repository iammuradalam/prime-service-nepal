namespace PrimeServiceNepal.Payments
{
    // Interface: anything that can take a payment.
    // Implemented by EsewaPayment, KhaltiPayment and CashPayment.
    // RentalCompany only knows this interface, so a new payment method
    // can be added later without changing RentalCompany.
    public interface IPaymentMethod
    {
        string Name { get; }
        PaymentReceipt Pay(decimal amount, string bookingReference);
    }
}
