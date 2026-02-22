namespace Payment.Domain.Enums
{
    public enum PaymentMethod : byte
    {
        Cash = 1,
        Card = 2,
        VNPay = 3,
        Momo = 4,
        BankTransfer = 5
    }
}
