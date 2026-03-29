namespace Payment.Domain.Enums
{
    public enum PaymentMethod : byte
    {
        Cash = 1,
        CreditCard = 2,
        BankTransfer = 3,
        VnPay = 4
    }
}
