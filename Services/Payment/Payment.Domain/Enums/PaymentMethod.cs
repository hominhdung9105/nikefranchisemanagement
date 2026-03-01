namespace Payment.Domain.Enums
{
    public enum PaymentMethod : byte
    {
        COD = 1, // Cash On Delivery
        Cash = 1, // Alias
        Card = 2,
        VNPay = 3,
        Momo = 4,
        BankTransfer = 5
    }
}
